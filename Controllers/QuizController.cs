using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuizPlatform.Data;
using QuizPlatform.Models;
using QuizPlatform.Models.ViewModels;

namespace QuizPlatform.Controllers
{
    public class QuizController : Controller
    {
        private readonly AppDbContext _context;

        // Injection de dépendance : EF Core nous donne le contexte automatiquement
        public QuizController(AppDbContext context)
        {
            _context = context;
        }

        // GET /Quiz/Index → liste de tous les quiz
        public async Task<IActionResult> Index()
        {
            var quizzes = await _context.Quizzes
                .Include(q => q.Questions) // charge les questions liées
                .OrderByDescending(q => q.DateCreation)
                .ToListAsync();

            return View(quizzes);
        }

        // GET /Quiz/Create → affiche le formulaire vide
        public IActionResult Create()
        {
            return View(new QuizCreateViewModel());
        }

        // POST /Quiz/Create → traite le formulaire soumis
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(QuizCreateViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                // Si le formulaire a des erreurs, on réaffiche avec les messages
                return View(viewModel);
            }

            // Construire l'objet Quiz à partir du ViewModel
            var quiz = new Quiz
            {
                Titre = viewModel.Titre,
                Description = viewModel.Description,
                DureeMinutes = viewModel.DureeMinutes,
                DateCreation = DateTime.Now
            };

            // Ajouter les questions et leurs choix
            foreach (var qvm in viewModel.Questions)
            {
                var question = new Question
                {
                    Enonce = qvm.Enonce,
                    Ordre = qvm.Ordre,
                    Choix = qvm.Choix.Select(cvm => new Choix
                    {
                        Texte = cvm.Texte,
                        EstCorrect = cvm.EstCorrect
                    }).ToList()
                };
                quiz.Questions.Add(question);
            }

            _context.Quizzes.Add(quiz);
            await _context.SaveChangesAsync();

            // Message flash de succès
            TempData["Succes"] = $"Le quiz \"{quiz.Titre}\" a été créé avec succès !";
            return RedirectToAction(nameof(Index));
        }

        // GET /Quiz/Details/5 → détail d'un quiz
        public async Task<IActionResult> Details(int id)
        {
            var quiz = await _context.Quizzes
                .Include(q => q.Questions)
                    .ThenInclude(q => q.Choix)
                .FirstOrDefaultAsync(q => q.Id == id);

            if (quiz == null) return NotFound();

            return View(quiz);
        }

        // POST /Quiz/Delete/5 → supprime un quiz
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var quiz = await _context.Quizzes.FindAsync(id);
            if (quiz != null)
            {
                _context.Quizzes.Remove(quiz);
                await _context.SaveChangesAsync();
                TempData["Succes"] = "Quiz supprimé.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}