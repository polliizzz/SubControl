using System.IO;
using Microsoft.EntityFrameworkCore;
using SubControl.Models;

namespace SubControl.Data;

public class AppDbContext : DbContext
{
    // База лежить поруч із exe-файлом, щоб проєкт не вимагав окремого налаштування SQL-сервера.
    private static readonly string DatabasePath = Path.Combine(AppContext.BaseDirectory, "subcontrol.db");

    public DbSet<Subscription> Subscriptions => Set<Subscription>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite($"Data Source={DatabasePath}");
    }
}
