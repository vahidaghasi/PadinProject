using Padin.Core.RequestResponse.Commands;
using OrganizationManagement.Core.Domain.Departments.Parameters;

namespace OrganizationManagement.Core.RequestResponse.Departments.Commands.UpdateDepartment;

public sealed class UpdateDepartmentCommand : ICommand
{
    public int Id { get; set; }

    public UpdateDepartmentParameter ToParameter() => new();
}