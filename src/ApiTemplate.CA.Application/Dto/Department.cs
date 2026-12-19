using System.ComponentModel.DataAnnotations;
using ApiTemplate.CA.Application.Dto.Common;

namespace ApiTemplate.CA.Application.Dto;

public record DepartmentDto(
    int id,
    string name,
    ICollection<EmployeeDto>? employees,
    int? averageSalary
);

public record DepartmentsFilterRequest(
    string? searchByName = null,
    PaginationParams? pagination = null
);

public record DepartmentToCreateRequest(
    string name
) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length > 200)
            yield return new ValidationResult(
                "Длина наименования отдела должна быть от 1 до 200 символов",
                [nameof(name)]
            );
    }
}