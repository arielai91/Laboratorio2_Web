namespace ActividadSoap.SoapApi.Models;

public class Producto
{
    public int Id { get; set; }
    public int IdTipo { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public double Valor { get; set; }
    public double Costo { get; set; }

    public TipoProducto? TipoProducto { get; set; }
}
