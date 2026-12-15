using ApiTemplate.CA.Application.Dto;
using ApiTemplate.CA.Application.Mapping.Interfaces;
using ApiTemplate.CA.Application.Mapping.Department;
using ApiTemplate.CA.Application.Mapping.Employee;
using ApiTemplate.CA.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;

namespace ApiTemplate.CA.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<EmployeeMapping>();
        services.AddSingleton<IEntityToDtoMapper<Employee, EmployeeDto>>(sp => sp.GetRequiredService<EmployeeMapping>());
        services.AddSingleton<IRequestToEntityMapper<EmployeeToCreateRequest, Employee>>(sp => sp.GetRequiredService<EmployeeMapping>());
        
        services.AddSingleton<DepartmentMapping>();
        services.AddSingleton<IEntityToDtoMapper<Department, DepartmentDto>>(sp => sp.GetRequiredService<DepartmentMapping>());
        services.AddSingleton<IRequestToEntityMapper<DepartmentToCreateRequest, Department>>(sp => sp.GetRequiredService<DepartmentMapping>());

        return services;
    }
}