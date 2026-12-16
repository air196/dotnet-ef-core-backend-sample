using ApiTemplate.CA.Application.Dto;
using ApiTemplate.CA.Application.Mapping.Interfaces;
using DepartmentEntity = ApiTemplate.CA.Domain.Entities.Department;

namespace ApiTemplate.CA.Application.Mapping.Department;

public class DepartmentMapping : IEntityToDtoMapper<DepartmentEntity, DepartmentDto>, IRequestToEntityMapper<DepartmentToCreateRequest, DepartmentEntity>
{
    DepartmentDto? IEntityToDtoMapper<DepartmentEntity, DepartmentDto>.ToDto(DepartmentEntity? entity)
    {
        return entity is null ? null : new DepartmentDto(
            id: entity.Id,
            name: entity.Name,
            employees: entity.Employees?.Select(e => new EmployeeDto(
                id: e.Id,
                fio: e.Fio,
                birthDate: e.BirthDate,
                hireDate: e.HireDate,
                salary: e.Salary,
                departmentId: e.DepartmentId,
                department: e.Department is null ? null : new DepartmentDto(
                    id: e.Department.Id,
                    name: e.Department.Name,
                    employees: null
                )
            )).ToList()
        );
    }

    public DepartmentEntity? ToEntity(DepartmentToCreateRequest? request)
    {
        return request is null ? null : new DepartmentEntity { Name = request.name };
    }
}