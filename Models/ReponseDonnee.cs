namespace QuizPlatform.Models
{
    // Une ReponseDonnee = la réponse d'un étudiant à UNE question
    // Elle permet de faire la correction après le quiz
    public class ReponseDonnee
    {
        // Identifiant unique
        public int Id { get; set; }

        // Lien vers la Tentative (clé étrangère)
        public int TentativeId { get; set; }
        public Tentative? Tentative { get; set; }

        // Quelle question a été répondue
        public int QuestionId { get; set; }
        public Question? Question { get; set; }

        // Quel choix l'étudiant a sélectionné
        public int ChoixSelectionneId { get; set; }
        public Choix? ChoixSelectionne { get; set; }
    }
}