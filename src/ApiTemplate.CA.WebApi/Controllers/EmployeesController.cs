using ApiTemplate.CA.Application.Dto;
using ApiTemplate.CA.Application.Dto.Common;
using ApiTemplate.CA.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiTemplate.CA.WebApi.Controllers;

[ApiController]
[Route("api/employees")]
public class EmployeesController(IAppService service) : ControllerBase
{
    [HttpPost("get_departments")]
    public async Task<ActionResult<PaginatedResult<DepartmentDto>>> GetDepartments(DepartmentsFilterRequest filter, CancellationToken cancellationToken)
    {
        return Ok(await service.GetDepartments(filter, cancellationToken));
    }

    [HttpPost("add_department")]
    public async Task<ActionResult<DepartmentDto>> AddDepartment(DepartmentToCreateRequest department, CancellationToken cancellationToken)
    {
        return Ok(await service.AddDepartment(department, cancellationToken));
    }

    [HttpPost("remove_departments")]
    public async Task<ActionResult> RemoveDepartments(EntitiesToRemoveRequest departmentsToRemove, CancellationToken cancellationToken)
    {
        await service.RemoveDepartments(departmentsToRemove, cancellationToken);
        return NoContent();
    }

    [HttpPost("get_employees")]
    public async Task<ActionResult<PaginatedResult<EmployeeDto>>> GetEmployees(EmployeesFilterRequest filter, CancellationToken cancellationToken)
    {
        return Ok(await service.GetEmployees(filter, cancellationToken));
    }

    [HttpPost("add_employee")]
    public async Task<ActionResult<EmployeeDto>> AddEmployee(EmployeeToCreateRequest employee, CancellationToken cancellationToken)
    {
        return Ok(await service.AddEmployee(employee, cancellationToken));
    }

    [HttpPost("remove_employees")]
    public async Task<ActionResult> RemoveEmployees(EntitiesToRemoveRequest employeesToRemove, CancellationToken cancellationToken)
    {
        await service.RemoveEmployees(employeesToRemove, cancellationToken);
        return NoContent();
    }
}
