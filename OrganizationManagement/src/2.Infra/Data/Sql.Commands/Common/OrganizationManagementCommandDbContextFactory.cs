using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace OrganizationManagement.Infra.Data.Sql.Commands.Common;

public sealed class OrganizationManagementCommandDbContextFactory : IDesignTimeDbContextFactory<OrganizationManagementCommandDbContext>
{
    public OrganizationManagementCommandDbContext CreateDbContext(string[] args)
    {
        var builder = new DbContextOptionsBuilder<OrganizationManagementCommandDbContext>();
        builder.UseNpgsql("Host=localhost;Port=5432;Database=OrganizationManagementDb;Username=postgres;Password=postgres")
               .UseSnakeCaseNamingConvention();
        return new OrganizationManagementCommandDbContext(builder.Options);
    }
}
