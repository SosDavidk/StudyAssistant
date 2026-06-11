using Microsoft.EntityFrameworkCore;

namespace StudyAssistant;

public class AppDbContext : DbContext
{
    // Ezeken keresztül fogunk tudni LINQ lekérdezéseket írni (pl. _context.Users.ToList())
    public DbSet<User> Users { get; set; }
    public DbSet<TaskItem> TaskItems { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Kapcsolati sztring a PostgreSQL adatbázisodhoz
        optionsBuilder.UseNpgsql("Host=localhost;Database=postgres;Username=postgres;Password=admin");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Mivel az adatbázisban kisbetűvel hoztuk létre a táblákat ("user", task_items),
        // itt szólnunk kell az EF-nek, hogy ne a C# osztályok nevét (Users, TaskItems) keresse.
        modelBuilder.Entity<User>().ToTable("user");
        modelBuilder.Entity<TaskItem>().ToTable("task_items");
    }
}