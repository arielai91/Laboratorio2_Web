using System.Xml.Serialization;

namespace ActividadSoap.SoapApi.Dtos;

[XmlType(Namespace = "http://tempuri.org/")]
public class TipoProductoDto
{
    [XmlElement(Order = 1)]
    public int Id { get; set; }

    [XmlElement(Order = 2)]
    public string Tipo { get; set; } = string.Empty;
}
