using System.ComponentModel.DataAnnotations;

namespace QuizPlatform.Models.ViewModels
{
    public class QuizCreateViewModel
    {
        [Required(ErrorMessage = "Le titre est obligatoire")]
        [StringLength(100, ErrorMessage = "100 caractères maximum")]
        [Display(Name = "Titre du quiz")]
        public string Titre { get; set; } = string.Empty;

        [Display(Name = "Description")]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Range(1, 180, ErrorMessage = "Entre 1 et 180 minutes")]
        [Display(Name = "Durée (minutes)")]
        public int DureeMinutes { get; set; } = 30;

        // Liste des questions du formulaire
        public List<QuestionViewModel> Questions { get; set; } = new();
    }

    public class QuestionViewModel
    {
        [Required(ErrorMessage = "L'énoncé est obligatoire")]
        public string Enonce { get; set; } = string.Empty;

        public int Ordre { get; set; }

        // Chaque question a exactement 4 choix
        public List<ChoixViewModel> Choix { get; set; } = new()
        {
            new ChoixViewModel { Texte = "", EstCorrect = false },
            new ChoixViewModel { Texte = "", EstCorrect = false },
            new ChoixViewModel { Texte = "", EstCorrect = false },
            new ChoixViewModel { Texte = "", EstCorrect = false },
        };
    }

    public class ChoixViewModel
    {
        [Required(ErrorMessage = "Le texte du choix est obligatoire")]
        public string Texte { get; set; } = string.Empty;

        // true = bonne réponse
        public bool EstCorrect { get; set; } = false;
    }
}