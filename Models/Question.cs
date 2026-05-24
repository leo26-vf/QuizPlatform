namespace QuizPlatform.Models
{
    // Une Question appartient à un seul Quiz
    // Elle contient plusieurs choix de réponse
    public class Question
    {
        // Identifiant unique
        public int Id { get; set; }

        // Le texte de la question (ex: "Quelle est la capitale de la France ?")
        public string Enonce { get; set; } = string.Empty;

        // Position de la question dans le quiz (1, 2, 3...)
        public int Ordre { get; set; }

        // Lien vers le Quiz parent (clé étrangère)
        public int QuizId { get; set; }
        public Quiz? Quiz { get; set; }

        // Liste des choix de réponse pour cette question
        public ICollection<Choix> Choix { get; set; } = new List<Choix>();
    }
}