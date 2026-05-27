using Padin.Core.ApplicationServices.Commands;
using Padin.Core.Domain.Exceptions;
using Padin.Core.RequestResponse.Commands;
using Padin.Utilities;
using OrganizationManagement.Core.Contracts.Departments.Commands;
using OrganizationManagement.Core.Domain.Departments.Entities;
using OrganizationManagement.Core.RequestResponse.Departments.Commands.DeleteDepartment;

namespace OrganizationManagement.Core.ApplicationService.Departments.Commands.DeleteDepartment;

public class DeleteDepartmentHandler : CommandHandler<DeleteDepartmentCommand>
{
    private readonly IDepartmentCommandRepository _departmentCommandRepository;

    public DeleteDepartmentHandler(PadinServices padinServices, IDepartmentCommandRepository departmentCommandRepository)
        : base(padinServices)
    {
        _departmentCommandRepository = departmentCommandRepository;
    }

    public override async Task<CommandResult> Handle(DeleteDepartmentCommand deleteDepartmentCommand)
    {
        Department entity = await _departmentCommandRepository.GetAsync(deleteDepartmentCommand.Id);

        if (entity is null)
        {
            throw new InvalidEntityStateException("VALIDATION_ERROR_NOT_EXIST", nameof(entity));
        }

        entity.Delete();

        _departmentCommandRepository.Delete(entity);

        await _departmentCommandRepository.CommitAsync();

        return await OkAsync();
    }
}