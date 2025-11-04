#nullable enable

public class Categori
{
    public int Id { get; set; }
    public required string Nombre { get; set; }
    public string? Descripcion { get; set; }

    // Relación uno a muchos con Productos
    public ICollection<Products>? Productos { get; set; }
}
