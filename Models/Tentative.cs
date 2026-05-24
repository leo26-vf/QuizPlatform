namespace QuizPlatform.Models
{
    // Une Tentative = un étudiant qui passe un quiz
    // Elle enregistre le score et la durée
    public class Tentative
    {
        // Identifiant unique
        public int Id { get; set; }

        // Quand l'étudiant a passé le quiz
        public DateTime DatePassage { get; set; } = DateTime.Now;

        // Nombre de bonnes réponses obtenues (ex: 7)
        public int ScoreObtenu { get; set; }

        // Nombre total de questions du quiz (ex: 10)
        public int TotalQuestions { get; set; }

        // Temps réel mis par l'étudiant en secondes
        public int DureeSecondes { get; set; }

        // Identifiant de l'étudiant qui a passé le quiz
        public string? EtudiantId { get; set; }

        // Lien vers le Quiz passé (clé étrangère)
        public int QuizId { get; set; }
        public Quiz? Quiz { get; set; }

        // Liste des réponses données pendant cette tentative
        public ICollection<ReponseDonnee> ReponsesDonnees { get; set; } = new List<ReponseDonnee>();
    }
}