using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace StoreProERP.Data.Context;

public class DesignTimeDbContextFactory
    : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder =
            new DbContextOptionsBuilder<ApplicationDbContext>();

        optionsBuilder.UseSqlServer(
            "Server=DESKTOP-3EHHQB8\\SQLEXPRESS;" +
            "Database=StoreProERP;" +
            "Trusted_Connection=True;" +
            "TrustServerCertificate=True;");

        return new ApplicationDbContext(optionsBuilder.Options);
    }
}