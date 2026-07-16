namespace ProductApi.Models;

public class Product
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    public decimal Precio { get; set; }

    public int Existencias { get; set; }

    public string TipoProducto { get; set; } = string.Empty;
}