using System.ComponentModel.DataAnnotations;

namespace ApiTemplate.CA.Application.Dto.Common;

public record PaginationParams(
    int PageSize,
    int PageNumber
) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        const int MinSaPageSize = 1, MaxPageSize = 100;
        if (PageSize < MinSaPageSize || PageSize > MaxPageSize)
            yield return new ValidationResult(
                $"Размер страницы должен быть от {MinSaPageSize} до {MaxPageSize}",
                [nameof(PageSize)]
            );

        const int MinPageNumber = 1, MaxPageNumber = int.MaxValue;
        if (PageNumber < MinPageNumber || PageNumber > MaxPageNumber)
            yield return new ValidationResult(
                $"Номер страницы должен быть от {MinPageNumber} до {MaxPageNumber}",
                [nameof(PageNumber)]
            );
    }
}