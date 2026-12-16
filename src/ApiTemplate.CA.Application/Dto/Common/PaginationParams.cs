using System.ComponentModel.DataAnnotations;

namespace ApiTemplate.CA.Application.Dto.Common;

public record PaginationParams(
    int pageSize,
    int pageNumber
) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        const int MinSaPageSize = 1, MaxPageSize = 100;
        if (pageSize < MinSaPageSize || pageSize > MaxPageSize)
            yield return new ValidationResult(
                $"Размер страницы должен быть от {MinSaPageSize} до {MaxPageSize}",
                [nameof(pageSize)]
            );

        const int MinPageNumber = 1, MaxPageNumber = int.MaxValue;
        if (pageNumber < MinPageNumber || pageNumber > MaxPageNumber)
            yield return new ValidationResult(
                $"Номер страницы должен быть от {MinPageNumber} до {MaxPageNumber}",
                [nameof(pageNumber)]
            );
    }
}