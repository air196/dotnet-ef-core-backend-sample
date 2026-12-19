using ApiTemplate.CA.Application.Dto;
using ApiTemplate.CA.Application.Dto.Common;
using ApiTemplate.CA.Application.Interfaces;
using ApiTemplate.CA.Application.Exceptions;
using ApiTemplate.CA.Application.Mapping.Interfaces;
using ApiTemplate.CA.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApiTemplate.CA.Application.Services;

public class AppService(IAppDbContext dbContext,
    IEntityToDtoMapper<Employee, EmployeeDto> empToDtoMapper,
    IRequestToEntityMapper<EmployeeToCreateRequest, Employee> empRequestToEntityMapper,
    IEntityToDtoMapper<Department, DepartmentDto> depToDtoMapper,
    IRequestToEntityMapper<DepartmentToCreateRequest, Department> depRequestToEntityMapper
) : IAppService
{
    public async Task<PaginatedResult<DepartmentDto>> GetDepartments(DepartmentsFilterRequest filter, CancellationToken cancellationToken = default)
    {
        var query = dbContext.Departments
            .Include(d => d.Employees)
            .Where(d => string.IsNullOrEmpty(filter.searchByName) || d.Name.ToLower().Trim().Contains(filter.searchByName.ToLower().Trim()))
            .OrderBy(d => d.Name)
            .AsNoTracking();
        var totalCount = await query.CountAsync(cancellationToken);
        if (filter.pagination is not null)
            query = query.Skip(filter.pagination.pageSize * (filter.pagination.pageNumber - 1)).Take(filter.pagination.pageSize);
        var departments = await query.ToListAsync(cancellationToken);
        return new PaginatedResult<DepartmentDto>(
            data: departments.Select(d => depToDtoMapper.ToDto(d)!).ToList(),
            totalCount: totalCount
        );
    }

    public async Task<DepartmentDto> AddDepartment(DepartmentToCreateRequest department, CancellationToken cancellationToken = default)
    {
        var exists = await dbContext.Departments.AsNoTracking().AnyAsync(d => d.Name.ToLower().Trim() == department.name.ToLower().Trim());
        if (exists)
            throw new BadRequestException("Отдел с таким именем уже существует");
        var addedDepartment = (await dbContext.Departments.AddAsync(depRequestToEntityMapper.ToEntity(department)!, cancellationToken)).Entity;
        await dbContext.SaveChangesAsync(cancellationToken);
        return depToDtoMapper.ToDto(addedDepartment)!;
    }

    public async Task RemoveDepartments(EntitiesToRemoveRequest departmentsToRemove, CancellationToken cancellationToken = default)
    {
        var departments = await dbContext.Departments.Include(d => d.Employees).Where(d => departmentsToRemove.ids.Contains(d.Id)).AsNoTracking().ToListAsync(cancellationToken);
        if (departments.Count != departmentsToRemove.ids.Distinct().Count())
            throw new NotFoundException("Некоторые отделы не найдены");
        if (departments.Any(d => d.Employees.Any()))
            throw new BadRequestException("В некоторых отделах есть сотрудники");
        dbContext.Departments.RemoveRange(departments);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<PaginatedResult<EmployeeDto>> GetEmployees(EmployeesFilterRequest filter, CancellationToken cancellationToken = default)
    {
        var query = dbContext.Employees
            .Include(e => e.Department)
            .Where(e => 
                (string.IsNullOrEmpty(filter.searchByFio) || e.Fio.ToLower().Trim().Contains(filter.searchByFio.ToLower().Trim()))
                && (filter.birthDate == null || (
                    (!filter.birthDate.start.HasValue || filter.birthDate.start <= e.BirthDate)
                    && (!filter.birthDate.end.HasValue || filter.birthDate.end >= e.BirthDate)
                ))
                && (filter.hireDate == null || (
                    (!filter.hireDate.start.HasValue || filter.hireDate.start <= e.HireDate)
                    && (!filter.hireDate.end.HasValue || filter.hireDate.end >= e.HireDate)
                ))
                && (filter.departments == null || !filter.departments.Any() || filter.departments.Contains(e.DepartmentId))
            )
            .OrderBy(e => e.Fio).ThenBy(e => e.HireDate).ThenBy(e => e.BirthDate).ThenBy(e => e.Salary)
            .AsNoTracking();
        var totalCount = await query.CountAsync(cancellationToken);
        if (filter.pagination is not null)
            query = query.Skip(filter.pagination.pageSize * (filter.pagination.pageNumber - 1)).Take(filter.pagination.pageSize);
        var employees = await query.ToListAsync(cancellationToken);
        return new PaginatedResult<EmployeeDto>(
            data: employees.Select(e => empToDtoMapper.ToDto(e)!).ToList(),
            totalCount: totalCount
        );
    }

    public async Task<EmployeeDto> AddEmployee(EmployeeToCreateRequest employee, CancellationToken cancellationToken = default)
    {
        var department = await dbContext.Departments.Include(d => d.Employees).SingleOrDefaultAsync(d => d.Id == employee.departmentId, cancellationToken);
        if (department is null)
            throw new NotFoundException("Отдел не найден");
        var emp = empRequestToEntityMapper.ToEntity(employee)!;
        department.Employees.Add(emp);
        await dbContext.SaveChangesAsync(cancellationToken);
        return empToDtoMapper.ToDto(emp)!;
    }

    public async Task RemoveEmployees(EntitiesToRemoveRequest employeesToRemove, CancellationToken cancellationToken = default)
    {
        var employees = await dbContext.Employees.Where(e => employeesToRemove.ids.Contains(e.Id)).AsNoTracking().ToListAsync(cancellationToken);
        if (employees.Count != employeesToRemove.ids.Distinct().Count())
            throw new NotFoundException("Некоторые сотрудники не найдены");
        dbContext.Employees.RemoveRange(employees);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}