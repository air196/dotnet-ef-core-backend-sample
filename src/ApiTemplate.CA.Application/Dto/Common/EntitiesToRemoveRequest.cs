namespace ApiTemplate.CA.Application.Dto.Common;

public record EntitiesToRemoveRequest(
    ICollection<int> ids
);