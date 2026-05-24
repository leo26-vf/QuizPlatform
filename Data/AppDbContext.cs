using Microsoft.EntityFrameworkCore;
using QuizPlatform.Models;

namespace QuizPlatform.Data
{
    public class AppDbContext : DbContext
    {
        // Le constructeur reçoit les options de configuration (chaîne de connexion, etc.)
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Chaque DbSet = une table dans SQLite
        public DbSet<Quiz> Quizzes { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Choix> Choix { get; set; }
        public DbSet<Tentative> Tentatives { get; set; }
        public DbSet<ReponseDonnee> ReponsesDonnees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Règle : quand un Quiz est supprimé, ses Questions le sont aussi
            modelBuilder.Entity<Question>()
                .HasOne(q => q.Quiz)
                .WithMany(quiz => quiz.Questions)
                .HasForeignKey(q => q.QuizId)
                .OnDelete(DeleteBehavior.Cascade);

            // Règle : quand une Question est supprimée, ses Choix le sont aussi
            modelBuilder.Entity<Choix>()
                .HasOne(c => c.Question)
                .WithMany(q => q.Choix)
                .HasForeignKey(c => c.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}