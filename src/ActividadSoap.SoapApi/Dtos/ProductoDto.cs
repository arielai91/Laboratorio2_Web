using System.Xml.Serialization;

namespace ActividadSoap.SoapApi.Dtos;

[XmlType(Namespace = "http://tempuri.org/")]
public class ProductoDto
{
    [XmlElement(Order = 1)]
    public int Id { get; set; }

    [XmlElement(Order = 2)]
    public int IdTipo { get; set; }

    [XmlElement(Order = 3)]
    public string Descripcion { get; set; } = string.Empty;

    [XmlElement(Order = 4)]
    public double Valor { get; set; }

    [XmlElement(Order = 5)]
    public double Costo { get; set; }
}
