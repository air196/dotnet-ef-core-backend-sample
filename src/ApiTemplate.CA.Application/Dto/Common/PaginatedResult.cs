namespace ApiTemplate.CA.Application.Dto.Common;

public record PaginatedResult<T>(
    ICollection<T> data,
    int totalCount
);