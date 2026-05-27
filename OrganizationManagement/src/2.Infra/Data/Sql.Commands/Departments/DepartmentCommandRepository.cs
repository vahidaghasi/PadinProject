using Padin.Infra.Data.Sql.Commands;
using OrganizationManagement.Core.Contracts.Departments.Commands;
using OrganizationManagement.Core.Domain.Departments.Entities;
using OrganizationManagement.Infra.Data.Sql.Commands.Common;

namespace OrganizationManagement.Infra.Data.Sql.Commands.Departments;

public sealed class DepartmentCommandRepository
    : BaseCommandRepository<Department, OrganizationManagementCommandDbContext, int>, IDepartmentCommandRepository
{
    public DepartmentCommandRepository(OrganizationManagementCommandDbContext dbContext) : base(dbContext)
    {
    }
}