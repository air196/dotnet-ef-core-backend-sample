namespace ApiTemplate.CA.Application.Mapping.Interfaces;

public interface IEntityToDtoMapper<in TEntity, out TDto>
{
    TDto? ToDto(TEntity? entity);
}

public interface IRequestToEntityMapper<in TRequest, out TEntity>
{
    TEntity? ToEntity(TRequest? request);
}