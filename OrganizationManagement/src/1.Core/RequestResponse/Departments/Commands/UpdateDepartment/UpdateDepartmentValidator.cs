using FluentValidation;

namespace OrganizationManagement.Core.RequestResponse.Departments.Commands.UpdateDepartment;

public sealed class UpdateDepartmentValidator : AbstractValidator<UpdateDepartmentCommand>
{
    public UpdateDepartmentValidator()
    {
        RuleFor(command => command.Id).GreaterThan(0);
    }
}
