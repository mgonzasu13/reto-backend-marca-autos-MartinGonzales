using MarcasAutos.Domain.Entities;

namespace MarcasAutos.Application.Abstractions;

public interface IMarcaAutoRepository
{
    Task<IReadOnlyCollection<MarcaAuto>> GetAllAsync(
        CancellationToken cancellationToken);
}
