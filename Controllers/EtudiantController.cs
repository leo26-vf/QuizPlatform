using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuizPlatform.Data;
using QuizPlatform.Models;
using QuizPlatform.Models.ViewModels;

namespace QuizPlatform.Controllers
{
    public class EtudiantController : Controller
    {
        private readonly AppDbContext _context;

        // Etudiant fictif (sera remplacé par l'auth en semaine 2)
        private const string ETUDIANT_FICTIF_ID = "etudiant-demo-001";

        public EtudiantController(AppDbContext context)
        {
            _context = context;
        }

        // ─────────────────────────────────────────
        // GET /Etudiant/Index → liste des quiz disponibles
        // ─────────────────────────────────────────
        public async Task<IActionResult> Index()
        {
            var quizzes = await _context.Quizzes
                .Include(q => q.Questions)
                .OrderByDescending(q => q.DateCreation)
                .ToListAsync();

            return View(quizzes);
        }

        // ─────────────────────────────────────────
        // GET /Etudiant/Passer/5 → affiche le quiz à passer
        // ─────────────────────────────────────────
        public async Task<IActionResult> Passer(int id)
        {
            var quiz = await _context.Quizzes
                .Include(q => q.Questions)
                    .ThenInclude(q => q.Choix)
                .FirstOrDefaultAsync(q => q.Id == id);

            if (quiz == null) return NotFound();

            // Construire le ViewModel de passage
            var viewModel = new QuizPassageViewModel
            {
                QuizId = quiz.Id,
                Titre = quiz.Titre,
                Description = quiz.Description,
                DureeMinutes = quiz.DureeMinutes,
                Questions = quiz.Questions
                    .OrderBy(q => q.Ordre)
                    .Select(q => new QuestionPassageViewModel
                    {
                        QuestionId = q.Id,
                        Enonce = q.Enonce,
                        Ordre = q.Ordre,
                        Choix = q.Choix.Select(c => new ChoixPassageViewModel
                        {
                            Id = c.Id,
                            Texte = c.Texte
                        }).ToList()
                    }).ToList()
            };

            // Stocker l'heure de début en session pour calculer la durée
            HttpContext.Session.SetString($"debut-quiz-{id}", DateTime.Now.ToString("o"));

            return View(viewModel);
        }

        // ─────────────────────────────────────────
        // POST /Etudiant/Soumettre → traite les réponses et calcule le score
        // ─────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Soumettre(QuizPassageViewModel viewModel)
        {
            // 1. Récupérer le quiz complet avec les bonnes réponses
            var quiz = await _context.Quizzes
                .Include(q => q.Questions)
                    .ThenInclude(q => q.Choix)
                .FirstOrDefaultAsync(q => q.Id == viewModel.QuizId);

            if (quiz == null) return NotFound();

            // 2. Calculer la durée réelle
            int dureeSecondes = 0;
            var debutStr = HttpContext.Session.GetString($"debut-quiz-{viewModel.QuizId}");
            if (debutStr != null && DateTime.TryParse(debutStr, out var debut))
            {
                dureeSecondes = (int)(DateTime.Now - debut).TotalSeconds;
            }

            // 3. Créer la Tentative
            var tentative = new Tentative
            {
                QuizId = viewModel.QuizId,
                EtudiantId = ETUDIANT_FICTIF_ID,
                DatePassage = DateTime.Now,
                TotalQuestions = quiz.Questions.Count,
                DureeSecondes = dureeSecondes
            };

            // 4. ─── LOGIQUE DE SCORE ───
            // Pour chaque question, comparer le choix donné avec EstCorrect=true
            int score = 0;
            var corrections = new List<CorrectionViewModel>();

            foreach (var questionPassee in viewModel.Questions)
            {
                // Retrouver la question dans la BDD
                var questionBdd = quiz.Questions
                    .FirstOrDefault(q => q.Id == questionPassee.QuestionId);

                if (questionBdd == null) continue;

                // Trouver la bonne réponse dans la BDD
                var bonneReponse = questionBdd.Choix
                    .FirstOrDefault(c => c.EstCorrect);

                // Trouver le choix que l'étudiant a sélectionné
                var choixEtudiant = questionBdd.Choix
                    .FirstOrDefault(c => c.Id == questionPassee.ChoixSelectionneId);

                // Est-ce correct ?
                bool estCorrect = choixEtudiant != null
                    && choixEtudiant.EstCorrect;

                if (estCorrect) score++;

                // Enregistrer la réponse donnée
                tentative.ReponsesDonnees.Add(new ReponseDonnee
                {
                    QuestionId = questionPassee.QuestionId,
                    ChoixSelectionneId = questionPassee.ChoixSelectionneId
                });

                // Préparer la correction pour l'affichage
                corrections.Add(new CorrectionViewModel
                {
                    Enonce = questionBdd.Enonce,
                    ReponseEtudiant = choixEtudiant?.Texte ?? "Sans réponse",
                    BonneReponse = bonneReponse?.Texte ?? "N/A",
                    EstCorrect = estCorrect
                });
            }

            tentative.ScoreObtenu = score;

            // 5. Sauvegarder en base de données
            _context.Tentatives.Add(tentative);
            await _context.SaveChangesAsync();

            // 6. Préparer la vue de résultat
            var resultat = new QuizResultatViewModel
            {
                TitreQuiz = quiz.Titre,
                ScoreObtenu = score,
                TotalQuestions = quiz.Questions.Count,
                DureeSecondes = dureeSecondes,
                Corrections = corrections
            };

            return View("Resultat", resultat);
        }

        // ─────────────────────────────────────────
        // GET /Etudiant/Historique → toutes les tentatives
        // ─────────────────────────────────────────
        public async Task<IActionResult> Historique()
        {
            var tentatives = await _context.Tentatives
                .Include(t => t.Quiz)
                .Where(t => t.EtudiantId == ETUDIANT_FICTIF_ID)
                .OrderByDescending(t => t.DatePassage)
                .ToListAsync();

            return View(tentatives);
        }
    }
}
