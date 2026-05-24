namespace QuizPlatform.Models
{
    // Un Quiz est créé par un enseignant
    // Il contient plusieurs questions
    public class Quiz
    {
        // Identifiant unique (généré automatiquement par la BDD)
        public int Id { get; set; }

        // Nom du quiz (ex: "Quiz de POO")
        public string Titre { get; set; } = string.Empty;

        // Courte description du quiz
        public string Description { get; set; } = string.Empty;

        // Durée limite en minutes (ex: 30)
        public int DureeMinutes { get; set; }

        // Date à laquelle le quiz a été créé
        public DateTime DateCreation { get; set; } = DateTime.Now;

        // Liste des questions qui appartiennent à ce quiz
        public ICollection<Question> Questions { get; set; } = new List<Question>();

        // Liste des tentatives faites sur ce quiz
        public ICollection<Tentative> Tentatives { get; set; } = new List<Tentative>();
    }
}