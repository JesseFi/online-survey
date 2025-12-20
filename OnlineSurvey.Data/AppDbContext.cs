using Microsoft.EntityFrameworkCore;
using OnlineSurvey.Domain.Entities;

namespace OnlineSurvey.Data;

public class AppDbContext : DbContext
{
    public DbSet<Survey> Surveys => Set<Survey>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<Alternative> Alternatives => Set<Alternative>();
    public DbSet<Answer> Answers => Set<Answer>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // (1:N)
        modelBuilder.Entity<Survey>()
            .HasMany(s => s.Questions)
            .WithOne()
            .HasForeignKey(q => q.SurveyId)
            .OnDelete(DeleteBehavior.Cascade); // Excluir questões ao excluir a pesquisa

        // (1:N)
        modelBuilder.Entity<Question>()
            .HasMany(q => q.Alternatives)
            .WithOne()
            .HasForeignKey(a => a.QuestionId)
            .OnDelete(DeleteBehavior.Cascade); // Excluir alternativas ao excluir a questão

        modelBuilder.Entity<Answer>().HasIndex(a => a.QuestionId);
        modelBuilder.Entity<Answer>().HasIndex(a => a.AlternativeId);
        modelBuilder.Entity<Answer>().HasIndex(a => a.AnsweredAt);

        modelBuilder.Entity<Survey>().Property(s => s.Status).HasConversion<int>(); // Converte o enum para int no banco
        modelBuilder.Entity<Survey>().HasIndex(s => s.Status);
        modelBuilder.Entity<Survey>().HasIndex(s => s.CreatedAt);
    }
}