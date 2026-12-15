using ApiTemplate.CA.Application.Dto;
using ApiTemplate.CA.Application.Dto.Common;

namespace ApiTemplate.CA.Application.Interfaces;

public interface IAppService
{
    Task<PaginatedResult<DepartmentDto>> GetDepartments(DepartmentsFilterRequest filter, CancellationToken cancellationToken = default);
    Task<DepartmentDto> CreateDepartment(DepartmentToCreateRequest department, CancellationToken cancellationToken = default);
    Task DeleteDepartment(int id, CancellationToken cancellationToken = default);

    Task<PaginatedResult<EmployeeDto>> GetEmployees(EmployeesFilterRequest filter, CancellationToken cancellationToken = default);
    Task<EmployeeDto> CreateEmployee(EmployeeToCreateRequest employee, CancellationToken cancellationToken = default);
    Task DeleteEmployee(int id, CancellationToken cancellationToken = default);
}
