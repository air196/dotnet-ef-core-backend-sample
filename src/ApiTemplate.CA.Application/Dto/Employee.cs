using System.ComponentModel.DataAnnotations;
using ApiTemplate.CA.Application.Dto.Common;

namespace ApiTemplate.CA.Application.Dto;

public record EmployeeDto(
    int id,
    string fio,
    DateOnly birthDate,
    DateOnly hireDate,
    int salary,
    int departmentId,
    DepartmentDto? department
);

public record EmployeesFilterRequest(
    PaginationParams pagination,
    string? searchByFio = null,
    OptionalDatesRangeRequest? birthDate = null,
    OptionalDatesRangeRequest? hireDate = null,
    ICollection<int>? departments = null
);

public record EmployeeToCreateRequest(
    string fio,
    DateOnly birthDate,
    int salary,
    int departmentId
) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        const int MaxFioLength = 500;
        if (string.IsNullOrWhiteSpace(fio) || fio.Length > MaxFioLength)
            yield return new ValidationResult(
                $"Длина ФИО должна быть от 1 до {MaxFioLength} символов",
                [nameof(fio)]
            );

        if (birthDate > DateOnly.FromDateTime(DateTime.Now))
            yield return new ValidationResult(
                "Дата рождения не может превышать текущую дату",
                [nameof(birthDate)]
            );

        const int MinSalary = 1, MaxSalary = 10_000_000;
        if (salary < MinSalary || salary > MaxSalary)
            yield return new ValidationResult(
                $"Зарплата должна быть от {MinSalary} до {MaxSalary}",
                [nameof(salary)]
            );

        const int MinDepartmentId = 0, MaxDepartmentId = int.MaxValue;
        if (departmentId < MinDepartmentId || departmentId > MaxDepartmentId)
            yield return new ValidationResult(
                $"Идентификатор отдела должен быть от {MinDepartmentId} до {MaxDepartmentId}",
                [nameof(departmentId)]
            );
    }
}