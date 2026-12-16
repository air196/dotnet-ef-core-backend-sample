using ApiTemplate.CA.Application.Dto;
using ApiTemplate.CA.Application.Dto.Common;

namespace ApiTemplate.CA.Application.Interfaces;

public interface IAppService
{
    Task<PaginatedResult<DepartmentDto>> GetDepartments(DepartmentsFilterRequest filter, CancellationToken cancellationToken = default);
    Task<DepartmentDto> AddDepartment(DepartmentToCreateRequest department, CancellationToken cancellationToken = default);
    Task RemoveDepartments(EntitiesToRemoveRequest departmentsToRemove, CancellationToken cancellationToken = default);

    Task<PaginatedResult<EmployeeDto>> GetEmployees(EmployeesFilterRequest filter, CancellationToken cancellationToken = default);
    Task<EmployeeDto> AddEmployee(EmployeeToCreateRequest employee, CancellationToken cancellationToken = default);
    Task RemoveEmployees(EntitiesToRemoveRequest employeesToRemove, CancellationToken cancellationToken = default);
}
