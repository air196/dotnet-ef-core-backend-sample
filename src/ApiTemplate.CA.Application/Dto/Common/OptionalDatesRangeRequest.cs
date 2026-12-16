using System.ComponentModel.DataAnnotations;

namespace ApiTemplate.CA.Application.Dto.Common;

public record OptionalDatesRangeRequest
(
    DateOnly? start,
    DateOnly? end
 ) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!start.HasValue && !end.HasValue)
            yield return new ValidationResult(
                $"Необходимо указать дату начала или дату окончания",
                [nameof(start), nameof(end)]
            );

        if (start.HasValue && end.HasValue && start.Value > end.Value)
            yield return new ValidationResult(
                $"Дата начала не может превышать дату окончания",
                [nameof(start), nameof(end)]
            );
    }
}