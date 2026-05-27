using Padin.Core.ApplicationServices.Commands;
using Padin.Core.RequestResponse.Commands;
using Padin.Utilities;
using OrganizationManagement.Core.Contracts.Departments.Commands;
using OrganizationManagement.Core.Domain.Departments.Entities;
using OrganizationManagement.Core.RequestResponse.Departments.Commands.CreateDepartment;

namespace OrganizationManagement.Core.ApplicationService.Departments.Commands.CreateDepartment;

public class CreateDepartmentHandler : CommandHandler<CreateDepartmentCommand, int>
{
    private readonly IDepartmentCommandRepository _departmentCommandRepository;

    public CreateDepartmentHandler(PadinServices padinServices, IDepartmentCommandRepository departmentCommandRepository): base(padinServices)
    {
        _departmentCommandRepository = departmentCommandRepository;
    }

    public override async Task<CommandResult<int>> Handle(CreateDepartmentCommand createDepartmentCommand)
    {
        Department entity = Department.Create(createDepartmentCommand.ToParameter());

        await _departmentCommandRepository.InsertAsync(entity);

        await _departmentCommandRepository.CommitAsync();

        return await OkAsync(entity.Id);
    }
}