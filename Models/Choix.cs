namespace QuizPlatform.Models
{
    // Un Choix est une option de réponse pour une Question
    // Un seul choix par question a EstCorrect = true
    public class Choix
    {
        // Identifiant unique
        public int Id { get; set; }

        // Le texte du choix (ex: "Paris")
        public string Texte { get; set; } = string.Empty;

        // true  = c'est la bonne réponse
        // false = c'est une mauvaise réponse
        public bool EstCorrect { get; set; } = false;

        // Lien vers la Question parente (clé étrangère)
        public int QuestionId { get; set; }
        public Question? Question { get; set; }
    }
}