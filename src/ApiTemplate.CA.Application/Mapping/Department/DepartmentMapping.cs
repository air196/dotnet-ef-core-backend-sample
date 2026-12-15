using ApiTemplate.CA.Application.Dto;
using ApiTemplate.CA.Application.Mapping.Interfaces;
using Dep = ApiTemplate.CA.Domain.Entities.Department;

namespace ApiTemplate.CA.Application.Mapping.Department;

public class DepartmentMapping : IEntityToDtoMapper<Dep, DepartmentDto>, IRequestToEntityMapper<DepartmentToCreateRequest, Dep>
{
    DepartmentDto? IEntityToDtoMapper<Dep, DepartmentDto>.ToDto(Dep? entity)
    {
        return entity is null ? null : new DepartmentDto(
            Id: entity.Id,
            Name: entity.Name,
            Employees: entity.Employees?.Select(e => new EmployeeDto(
                Id: e.Id,
                Fio: e.Fio,
                BirthDate: e.BirthDate,
                HireDate: e.HireDate,
                Salary: e.Salary,
                DepartmentId: e.DepartmentId,
                Department: e.Department is null ? null : new DepartmentDto(
                    Id: e.Department.Id,
                    Name: e.Department.Name,
                    Employees: null
                )
            )).ToList()
        );
    }

    public Dep? ToEntity(DepartmentToCreateRequest? request)
    {
        return request is null ? null : new Dep { Name = request.Name };
    }
}