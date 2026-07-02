using MarcasAutos.Application.Abstractions;
using MarcasAutos.Application.Contracts;

namespace MarcasAutos.Application.UseCases;

public sealed class GetMarcasAutosQuery(IMarcaAutoRepository repository)
    : IGetMarcasAutosQuery
{
    public async Task<IReadOnlyCollection<MarcaAutoResponse>> ExecuteAsync(
        CancellationToken cancellationToken)
    {
        var marcas = await repository.GetAllAsync(cancellationToken);

        return marcas
            .Select(marca => new MarcaAutoResponse(marca.Id, marca.Nombre))
            .ToArray();
    }
}
