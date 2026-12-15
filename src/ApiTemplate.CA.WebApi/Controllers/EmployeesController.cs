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

    [HttpPost("create_department")]
    public async Task<ActionResult<DepartmentDto>> CreateDepartment(DepartmentToCreateRequest department, CancellationToken cancellationToken)
    {
        return Ok(await service.CreateDepartment(department, cancellationToken));
    }

    [HttpGet("delete_department")]
    public async Task<ActionResult> DeleteDepartment(int id, CancellationToken cancellationToken)
    {
        await service.DeleteDepartment(id, cancellationToken);
        return NoContent();
    }

    [HttpPost("get_employees")]
    public async Task<ActionResult<PaginatedResult<EmployeeDto>>> GetEmployees(EmployeesFilterRequest filter, CancellationToken cancellationToken)
    {
        return Ok(await service.GetEmployees(filter, cancellationToken));
    }

    [HttpPost("create_employee")]
    public async Task<ActionResult<EmployeeDto>> CreateEmployee(EmployeeToCreateRequest employee, CancellationToken cancellationToken)
    {
        return Ok(await service.CreateEmployee(employee, cancellationToken));
    }

    [HttpGet("delete_employee")]
    public async Task<ActionResult> DeleteEmployee(int id, CancellationToken cancellationToken)
    {
        await service.DeleteEmployee(id, cancellationToken);
        return NoContent();
    }
}
