using MarcasAutos.Application.Abstractions;
using MarcasAutos.Domain.Entities;
using MarcasAutos.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MarcasAutos.Infrastructure.Repositories;

public sealed class MarcaAutoRepository(AppDbContext dbContext)
    : IMarcaAutoRepository
{
    public async Task<IReadOnlyCollection<MarcaAuto>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        return await dbContext.MarcasAutos
            .AsNoTracking()
            .OrderBy(marca => marca.Id)
            .ToListAsync(cancellationToken);
    }
}
