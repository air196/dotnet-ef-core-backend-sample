using ApiTemplate.CA.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApiTemplate.CA.Application.Interfaces;

public interface IAppDbContext
{
    DbSet<Department> Departments { get; }
    DbSet<Employee> Employees { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}