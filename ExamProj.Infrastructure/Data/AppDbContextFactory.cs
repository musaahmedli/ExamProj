using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ExamProj.Infrastructure.Data;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        
        optionsBuilder.UseSqlServer(
            "Server=exam_mssql;Database=ExamDb;User Id=sa;Password=Password12!;TrustServerCertificate=True");

        return new AppDbContext(optionsBuilder.Options);
    }
}