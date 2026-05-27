using Padin.Core.Domain.Events;

namespace OrganizationManagement.Core.Domain.Departments.Events;

public sealed record DepartmentUpdated(Guid BusinessId) : IDomainEvent;