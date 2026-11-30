using Dapper;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace GradeData;

public sealed class Grade
{
    public int Id { get; set; }
    public string Student { get; set; } = "";
    public int Score { get; set; }
}

public sealed class GradeContext(string path) : DbContext
{
    public DbSet<Grade> Grades => Set<Grade>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite($"Data Source={path}");
}

public static class Lab
{
    public static async Task<int> RunAsync(string path)
    {
        await using (GradeContext db = new(path))
        {
            await db.Database.EnsureCreatedAsync();
            db.Grades.Add(new Grade { Student = "ნინო", Score = 85 });
            await db.SaveChangesAsync();

            Grade tracked = await db.Grades.SingleAsync();
            tracked.Score = 90;
            await db.SaveChangesAsync();

            Grade copy = await db.Grades.AsNoTracking().SingleAsync();
            copy.Score = 0;
            await db.SaveChangesAsync();
        }

        await using SqliteConnection conn = new($"Data Source={path}");
        await conn.OpenAsync();
        return await conn.QuerySingleAsync<int>(
            "SELECT Score FROM Grades WHERE Student = @student",
            new { student = "ნინო" });
    }
}
