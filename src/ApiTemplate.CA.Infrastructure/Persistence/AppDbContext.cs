using ApiTemplate.CA.Application.Interfaces;
using ApiTemplate.CA.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApiTemplate.CA.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IAppDbContext
{
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Employee> Employees => Set<Employee>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Department>(entity =>
        {
            entity.ToTable("departments");

            entity.HasKey(d => d.Id).HasName("departments_PK");
            entity.Property(d => d.Id).HasColumnName("id");
            
            entity.Property(d => d.Name).HasColumnName("name").HasMaxLength(200).IsRequired();

            entity.HasIndex(e => e.Name).IsUnique().HasDatabaseName("departments_name_UK");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.ToTable("employees");

            entity.HasKey(e => e.Id).HasName("employees_PK");
            entity.Property(e => e.Id).HasColumnName("id");

            entity.Property(e => e.Fio).HasColumnName("fio").HasMaxLength(500).IsRequired();

            entity.Property(e => e.BirthDate).HasColumnName("birth_date").IsRequired();

            entity.Property(e => e.HireDate).HasColumnName("hire_date").IsRequired();

            entity.Property(e => e.Salary).HasColumnName("salary").IsRequired();
                  
            entity.Property(e => e.DepartmentId).HasColumnName("department_id").IsRequired();

            entity.HasOne(e => e.Department)
            .WithMany(d => d.Employees)
            .HasForeignKey(e => e.DepartmentId)
            .HasConstraintName("employees_department_FK")
            .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
