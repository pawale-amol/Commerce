using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Commerce.Infrastructure.Persistence;

public class CommerceDbContextFactory : IDesignTimeDbContextFactory<CommerceDbContext>
{
    public CommerceDbContext CreateDbContext(string[] args)
    {
        var config = new ConfigurationBuilder()
            .AddUserSecrets("1ca86958-b2ad-4205-8d26-247deba91573")
            .Build();

        var connectionString = config.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string 'DefaultConnection' not found in user secrets.");

        var options = new DbContextOptionsBuilder<CommerceDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new CommerceDbContext(options);
    }
}
