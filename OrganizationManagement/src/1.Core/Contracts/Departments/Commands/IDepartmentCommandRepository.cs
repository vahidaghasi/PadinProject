using Padin.Core.Contracts.Data.Commands;
using OrganizationManagement.Core.Domain.Departments.Entities;

namespace OrganizationManagement.Core.Contracts.Departments.Commands;

public interface IDepartmentCommandRepository : ICommandRepository<Department, int>
{
}