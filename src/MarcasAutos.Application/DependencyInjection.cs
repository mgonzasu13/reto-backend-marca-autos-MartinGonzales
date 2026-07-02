using MarcasAutos.Application.Abstractions;
using MarcasAutos.Application.UseCases;
using Microsoft.Extensions.DependencyInjection;

namespace MarcasAutos.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<IGetMarcasAutosQuery, GetMarcasAutosQuery>();
        return services;
    }
}
