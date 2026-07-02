using MarcasAutos.Api.Controllers;
using MarcasAutos.Application;
using MarcasAutos.Application.Abstractions;
using MarcasAutos.Application.Contracts;
using MarcasAutos.Application.UseCases;
using MarcasAutos.Domain.Entities;
using MarcasAutos.Infrastructure;
using MarcasAutos.Infrastructure.Persistence;
using MarcasAutos.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MarcasAutos.Api.Tests.Controllers;

public sealed class MarcasAutosControllerTests
{
    [Fact]
    public async Task GetAll_ConDatos_RetornaOkConMarcasOrdenadas()
    {
        await using var context = await CreateContextAsync();
        var controller = CreateController(context);

        var result = await controller.GetAll(CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var marcas = Assert.IsAssignableFrom<
            IReadOnlyCollection<MarcaAutoResponse>>(okResult.Value);

        Assert.Equal(3, marcas.Count);
        Assert.Collection(
            marcas,
            marca => Assert.Equal(
                new MarcaAutoResponse(1, "Toyota"), marca),
            marca => Assert.Equal(
                new MarcaAutoResponse(2, "Ford"), marca),
            marca => Assert.Equal(
                new MarcaAutoResponse(3, "Volkswagen"), marca));
    }

    [Fact]
    public async Task GetAll_SinDatos_RetornaOkConListaVacia()
    {
        await using var context = await CreateContextAsync();
        context.MarcasAutos.RemoveRange(context.MarcasAutos);
        await context.SaveChangesAsync();
        var controller = CreateController(context);

        var result = await controller.GetAll(CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var marcas = Assert.IsAssignableFrom<
            IReadOnlyCollection<MarcaAutoResponse>>(okResult.Value);
        Assert.Empty(marcas);
    }

    [Fact]
    public async Task DataSeed_CreaLasTresMarcasRequeridas()
    {
        await using var context = await CreateContextAsync();

        var nombres = await context.MarcasAutos
            .OrderBy(marca => marca.Id)
            .Select(marca => marca.Nombre)
            .ToListAsync();

        Assert.Equal(["Toyota", "Ford", "Volkswagen"], nombres);
    }

    [Fact]
    public async Task Modelo_ConfiguraNombreRequeridoYUnico()
    {
        await using var context = await CreateContextAsync();

        var entityType = context.Model.FindEntityType(typeof(MarcaAuto));
        var nombre = entityType?.FindProperty(nameof(MarcaAuto.Nombre));
        var uniqueIndex = entityType?.GetIndexes()
            .Single(index => index.Properties.Contains(nombre!));

        Assert.NotNull(entityType);
        Assert.Equal("MarcasAutos", entityType.GetTableName());
        Assert.NotNull(nombre);
        Assert.False(nombre.IsNullable);
        Assert.Equal(100, nombre.GetMaxLength());
        Assert.True(uniqueIndex?.IsUnique);
    }

    [Fact]
    public void MarcaAuto_NormalizaElNombreYRechazaVacios()
    {
        var marca = new MarcaAuto(10, "  Honda  ");

        Assert.Equal(10, marca.Id);
        Assert.Equal("Honda", marca.Nombre);
        Assert.Throws<ArgumentException>(() => new MarcaAuto(11, "  "));
    }

    [Fact]
    public void DependencyInjection_RegistraLasCapasDeCleanArchitecture()
    {
        var services = new ServiceCollection();
        services.AddApplication();
        services.AddInfrastructure(
            "Host=localhost;Database=test;Username=test;Password=test");

        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        Assert.IsType<GetMarcasAutosQuery>(
            scope.ServiceProvider.GetRequiredService<IGetMarcasAutosQuery>());
        Assert.IsType<MarcaAutoRepository>(
            scope.ServiceProvider.GetRequiredService<IMarcaAutoRepository>());
        Assert.NotNull(
            scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    private static MarcasAutosController CreateController(
        AppDbContext context)
    {
        var repository = new MarcaAutoRepository(context);
        var query = new GetMarcasAutosQuery(repository);
        return new MarcasAutosController(query);
    }

    private static async Task<AppDbContext> CreateContextAsync()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"MarcasAutosTests-{Guid.NewGuid()}")
            .Options;

        var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();
        return context;
    }
}
