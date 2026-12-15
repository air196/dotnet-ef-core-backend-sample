using System.ComponentModel.DataAnnotations;
using ApiTemplate.CA.Application.Dto.Common;

namespace ApiTemplate.CA.Application.Dto;

public record DepartmentDto(
    int Id,
    string Name,
    ICollection<EmployeeDto>? Employees
);

public record DepartmentsFilterRequest(
    string? Name = null,
    PaginationParams? Pagination = null
);

public record DepartmentToCreateRequest(
    string Name
) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(Name) || Name.Length > 200)
            yield return new ValidationResult(
                "Длина наименования отдела должна быть от 1 до 200 символов",
                [nameof(Name)]
            );
    }
}