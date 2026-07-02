using MarcasAutos.Application.Abstractions;
using MarcasAutos.Application.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace MarcasAutos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class MarcasAutosController(IGetMarcasAutosQuery query)
    : ControllerBase
{
    /// <summary>
    /// Obtiene todas las marcas de autos registradas.
    /// </summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyCollection<MarcaAutoResponse>>(
        StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<MarcaAutoResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        var marcas = await query.ExecuteAsync(cancellationToken);

        return Ok(marcas);
    }
}
