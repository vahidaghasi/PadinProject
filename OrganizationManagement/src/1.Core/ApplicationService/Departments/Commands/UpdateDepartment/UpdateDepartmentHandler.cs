using Padin.Core.ApplicationServices.Commands;
using Padin.Core.Domain.Exceptions;
using Padin.Core.RequestResponse.Commands;
using Padin.Utilities;
using OrganizationManagement.Core.Contracts.Departments.Commands;
using OrganizationManagement.Core.Domain.Departments.Entities;
using OrganizationManagement.Core.RequestResponse.Departments.Commands.UpdateDepartment;

namespace OrganizationManagement.Core.ApplicationService.Departments.Commands.UpdateDepartment;

public class UpdateDepartmentHandler : CommandHandler<UpdateDepartmentCommand>
{
    private readonly IDepartmentCommandRepository _departmentCommandRepository;

    public UpdateDepartmentHandler(PadinServices padinServices, IDepartmentCommandRepository departmentCommandRepository)
        : base(padinServices)
    {
        _departmentCommandRepository = departmentCommandRepository;
    }

    public override async Task<CommandResult> Handle(UpdateDepartmentCommand updateDepartmentCommand)
    {
        Department entity = await _departmentCommandRepository.GetAsync(updateDepartmentCommand.Id);

        if (entity is null)
        {
            throw new InvalidEntityStateException("VALIDATION_ERROR_NOT_EXIST", nameof(entity));
        }

        entity.Update(updateDepartmentCommand.ToParameter());

        await _departmentCommandRepository.CommitAsync();

        return await OkAsync();
    }
}