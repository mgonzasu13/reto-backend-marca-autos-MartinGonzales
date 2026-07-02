namespace MarcasAutos.Domain.Entities;

public sealed class MarcaAuto
{
    private MarcaAuto()
    {
    }

    public MarcaAuto(int id, string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ArgumentException(
                "El nombre de la marca es obligatorio.",
                nameof(nombre));
        }

        Id = id;
        Nombre = nombre.Trim();
    }

    public int Id { get; private set; }

    public string Nombre { get; private set; } = string.Empty;
}
