using ApiTemplate.CA.Application.Dto;
using ApiTemplate.CA.Application.Mapping.Interfaces;
using Emp = ApiTemplate.CA.Domain.Entities.Employee;

namespace ApiTemplate.CA.Application.Mapping.Employee;

public class EmployeeMapping : IEntityToDtoMapper<Emp, EmployeeDto>, IRequestToEntityMapper<EmployeeToCreateRequest, Emp>
{
    EmployeeDto? IEntityToDtoMapper<Emp, EmployeeDto>.ToDto(Emp? entity)
    {
        return entity is null ? null : new EmployeeDto(
            Id: entity.Id,
            Fio: entity.Fio,
            BirthDate: entity.BirthDate,
            HireDate: entity.HireDate,
            Salary: entity.Salary,
            DepartmentId: entity.DepartmentId,
            Department: entity.Department is null ? null : new DepartmentDto(
                Id: entity.Department.Id,
                Name: entity.Department.Name,
                Employees: null
            )
        );
    }
    
    public Emp? ToEntity(EmployeeToCreateRequest? request)
    {
        return request is null ? null : new Emp
        {
            Fio = request.Fio,
            BirthDate = request.BirthDate,
            HireDate = DateOnly.FromDateTime(DateTime.Now),
            Salary = request.Salary,
            DepartmentId = request.DepartmentId
        };
    }
}