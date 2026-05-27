using Padin.Core.Domain.Entities;
using OrganizationManagement.Core.Domain.Departments.Events;
using OrganizationManagement.Core.Domain.Departments.Parameters;
using Padin.Core.Domain.Toolkits.ValueObjects;

namespace OrganizationManagement.Core.Domain.Departments.Entities;

public sealed class Department : AggregateRoot<int>
{
    public bool Deleted { get; private set; }
    public Title  Title { get; private set; }


    #region Constructors
    private Department()
    {
    }

    private Department(CreateDepartmentParameter parameter)
    {
        ArgumentNullException.ThrowIfNull(parameter);
        BusinessId = parameter.BusinessId;
        Title=parameter.Title;
        AddEvent(new DepartmentCreated(BusinessId.Value));
    }

    public static Department Create(CreateDepartmentParameter parameter) => new(parameter);
    #endregion

    #region Commands
    public void Update(UpdateDepartmentParameter parameter)
    {
        ArgumentNullException.ThrowIfNull(parameter);
        AddEvent(new DepartmentUpdated(BusinessId.Value));
    }

    public void Delete()
    {
        if (Deleted)
        {
            return;
        }

        Deleted = true;
        AddEvent(new DepartmentDeleted(BusinessId.Value));
    }
    #endregion
}
