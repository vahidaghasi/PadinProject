using Microsoft.EntityFrameworkCore;
using Padin.Infra.Data.Sql.Queries;
using System.Reflection;

namespace OrganizationManagement.Infra.Data.Sql.Queries.Common;

public sealed class OrganizationManagementQueryDbContext : BaseQueryDbContext
{
    public OrganizationManagementQueryDbContext(DbContextOptions<OrganizationManagementQueryDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(builder);
    }
}
