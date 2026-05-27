using FluentValidation;

namespace OrganizationManagement.Core.RequestResponse.Departments.Commands.DeleteDepartment;

public sealed class DeleteDepartmentValidator : AbstractValidator<DeleteDepartmentCommand>
{
    public DeleteDepartmentValidator()
    {
        RuleFor(command => command.Id).GreaterThan(0);
    }
}
