using System.ComponentModel.DataAnnotations;
using ApiTemplate.CA.Application.Dto.Common;

namespace ApiTemplate.CA.Application.Dto;

public record EmployeeDto(
    int Id,
    string Fio,
    DateOnly BirthDate,
    DateOnly HireDate,
    int Salary,
    int DepartmentId,
    DepartmentDto? Department
);

public record EmployeesFilterRequest(
    PaginationParams Pagination,
    string? Fio = null
);

public record EmployeeToCreateRequest(
    string Fio,
    DateOnly BirthDate,
    int Salary,
    int DepartmentId
) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        const int MaxFioLength = 500;
        if (string.IsNullOrWhiteSpace(Fio) || Fio.Length > MaxFioLength)
            yield return new ValidationResult(
                $"Длина ФИО должна быть от 1 до {MaxFioLength} символов",
                [nameof(Fio)]
            );

        if (BirthDate > DateOnly.FromDateTime(DateTime.Now))
            yield return new ValidationResult(
                "Дата рождения не может превышать текущую дату",
                [nameof(BirthDate)]
            );

        const int MinSalary = 1, MaxSalary = 10_000_000;
        if (Salary < MinSalary || Salary > MaxSalary)
            yield return new ValidationResult(
                $"Зарплата должна быть от {MinSalary} до {MaxSalary}",
                [nameof(Salary)]
            );

        const int MinDepartmentId = 0, MaxDepartmentId = int.MaxValue;
        if (DepartmentId < MinDepartmentId || DepartmentId > MaxDepartmentId)
            yield return new ValidationResult(
                $"Идентификатор отдела должен быть от {MinDepartmentId} до {MaxDepartmentId}",
                [nameof(DepartmentId)]
            );
    }
}