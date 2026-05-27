using Microsoft.EntityFrameworkCore;
using Padin.Extensions.Events.Outbox.Dal.EF;
using System.Reflection;

namespace OrganizationManagement.Infra.Data.Sql.Commands.Common;

public sealed class OrganizationManagementCommandDbContext : BaseOutboxCommandDbContext
{
    public OrganizationManagementCommandDbContext(DbContextOptions<OrganizationManagementCommandDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(builder);
    }
}
