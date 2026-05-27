using Padin.Core.RequestResponse.Commands;

namespace OrganizationManagement.Core.RequestResponse.Departments.Commands.DeleteDepartment;

public sealed class DeleteDepartmentCommand : ICommand
{
    public int Id { get; set; }
}