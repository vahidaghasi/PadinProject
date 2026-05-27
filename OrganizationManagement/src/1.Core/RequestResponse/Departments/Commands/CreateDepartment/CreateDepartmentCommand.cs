using Padin.Core.RequestResponse.Commands;
using OrganizationManagement.Core.Domain.Departments.Parameters;

namespace OrganizationManagement.Core.RequestResponse.Departments.Commands.CreateDepartment;

public sealed class CreateDepartmentCommand : ICommand<int>
{
    public Guid BusinessId { get; set; }
    public string Title { get; set; }
    public CreateDepartmentParameter ToParameter() => new(BusinessId,Title);
}