using MarcasAutos.Application.Contracts;

namespace MarcasAutos.Application.Abstractions;

public interface IGetMarcasAutosQuery
{
    Task<IReadOnlyCollection<MarcaAutoResponse>> ExecuteAsync(
        CancellationToken cancellationToken);
}
