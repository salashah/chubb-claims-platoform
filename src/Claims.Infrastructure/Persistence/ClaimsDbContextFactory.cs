
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Claims.Infrastructure.Persistence;

public class ClaimsDbContextFactory
    : IDesignTimeDbContextFactory<ClaimsDbContext>
{
    public ClaimsDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder =
            new DbContextOptionsBuilder<ClaimsDbContext>();

        optionsBuilder.UseNpgsql(
             "Host=localhost;Port=5432;Database=chubb_claims;Username=claims_user;Password=ChubbLocal_2026!");

        return new ClaimsDbContext(optionsBuilder.Options);
    }
}
