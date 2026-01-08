namespace ActividadSoap.SoapApi.Models;

public class TipoProducto
{
    public int Id { get; set; }
    public string Tipo { get; set; } = string.Empty;

    public List<Producto> Productos { get; set; } = new();
}
