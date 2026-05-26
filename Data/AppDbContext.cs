using Microsoft.EntityFrameworkCore;
using LibraryApi.Models;

namespace LibraryApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Book> Books { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Book>().HasData(
            new Book
            {
                Id = 1,
                Title = "Мастер и Маргарита",
                Author = "Михаил Булгаков",
                Description = "Роман о сатане, посетившем Москву 1930-х годов.",
                IsRead = true,
                AddedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Book
            {
                Id = 2,
                Title = "Преступление и наказание",
                Author = "Фёдор Достоевский",
                Description = "Роман о морали, вине и искуплении.",
                IsRead = true,
                AddedAt = new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc)
            },
            new Book
            {
                Id = 3,
                Title = "Война и мир",
                Author = "Лев Толстой",
                Description = "Эпопея о русском обществе в эпоху Наполеоновских войн.",
                IsRead = false,
                AddedAt = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc)
            },
            new Book
            {
                Id = 4,
                Title = "Евгений Онегин",
                Author = "Александр Пушкин",
                Description = "Роман в стихах о русской жизни.",
                IsRead = false,
                AddedAt = new DateTime(2026, 1, 4, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}