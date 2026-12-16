using ApiTemplate.CA.Application.Dto;
using ApiTemplate.CA.Application.Mapping.Interfaces;
using EmployeeEntity = ApiTemplate.CA.Domain.Entities.Employee;

namespace ApiTemplate.CA.Application.Mapping.Employee;

public class EmployeeMapping : IEntityToDtoMapper<EmployeeEntity, EmployeeDto>, IRequestToEntityMapper<EmployeeToCreateRequest, EmployeeEntity>
{
    EmployeeDto? IEntityToDtoMapper<EmployeeEntity, EmployeeDto>.ToDto(EmployeeEntity? entity)
    {
        return entity is null ? null : new EmployeeDto(
            id: entity.Id,
            fio: entity.Fio,
            birthDate: entity.BirthDate,
            hireDate: entity.HireDate,
            salary: entity.Salary,
            departmentId: entity.DepartmentId,
            department: entity.Department is null ? null : new DepartmentDto(
                id: entity.Department.Id,
                name: entity.Department.Name,
                averageSalary: null,
                employees: null
            )
        );
    }
    
    public EmployeeEntity? ToEntity(EmployeeToCreateRequest? request)
    {
        return request is null ? null : new EmployeeEntity
        {
            Fio = request.fio,
            BirthDate = request.birthDate,
            HireDate = DateOnly.FromDateTime(DateTime.Now),
            Salary = request.salary,
            DepartmentId = request.departmentId
        };
    }
}