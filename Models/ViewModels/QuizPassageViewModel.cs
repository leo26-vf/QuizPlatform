namespace QuizPlatform.Models.ViewModels
{
    // Ce que la vue reçoit pour afficher le quiz à passer
    public class QuizPassageViewModel
    {
        public int QuizId { get; set; }
        public string Titre { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int DureeMinutes { get; set; }

        // Les questions avec leurs choix
        public List<QuestionPassageViewModel> Questions { get; set; } = new();
    }

    public class QuestionPassageViewModel
    {
        public int QuestionId { get; set; }
        public string Enonce { get; set; } = string.Empty;
        public int Ordre { get; set; }

        // Les choix disponibles pour cette question
        public List<ChoixPassageViewModel> Choix { get; set; } = new();

        // L'id du choix que l'étudiant a sélectionné (rempli au POST)
        public int ChoixSelectionneId { get; set; }
    }

    public class ChoixPassageViewModel
    {
        public int Id { get; set; }
        public string Texte { get; set; } = string.Empty;
    }
}