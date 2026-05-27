using FluentValidation;

namespace OrganizationManagement.Core.RequestResponse.Departments.Commands.CreateDepartment;

public sealed class CreateDepartmentValidator : AbstractValidator<CreateDepartmentCommand>
{
    public CreateDepartmentValidator()
    {
        RuleFor(command => command.BusinessId).NotEmpty();
    }
}
