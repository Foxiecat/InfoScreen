namespace InfoScreen.Api.Features.Shared.Interfaces;

public interface IBaseMapper<in TRequest, out TResponse, TEntity>
{
    TEntity ToEntity(TRequest request);
    TResponse ToResponse(TEntity entity);
}
