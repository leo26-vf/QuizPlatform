namespace QuizPlatform.Models.ViewModels
{
    // Ce que la vue de résultat reçoit après soumission
    public class QuizResultatViewModel
    {
        public string TitreQuiz { get; set; } = string.Empty;
        public int ScoreObtenu { get; set; }
        public int TotalQuestions { get; set; }
        public int DureeSecondes { get; set; }

        // Pourcentage de réussite (calculé automatiquement)
        public int Pourcentage => TotalQuestions == 0
            ? 0
            : (int)Math.Round((double)ScoreObtenu / TotalQuestions * 100);

        // Détail question par question pour la correction
        public List<CorrectionViewModel> Corrections { get; set; } = new();
    }

    public class CorrectionViewModel
    {
        public string Enonce { get; set; } = string.Empty;
        public string ReponseEtudiant { get; set; } = string.Empty;
        public string BonneReponse { get; set; } = string.Empty;
        public bool EstCorrect { get; set; }
    }
}