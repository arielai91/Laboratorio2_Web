using System.ServiceModel;
using ActividadSoap.SoapApi.Dtos;

namespace ActividadSoap.SoapApi.Services;

[ServiceContract(Namespace = "http://tempuri.org/")]
public interface IProductoSoapService
{
    [OperationContract(Action = "http://tempuri.org/ListTipos")]
    List<TipoProductoDto> ListTipos();

    [OperationContract(Action = "http://tempuri.org/GetTipo")]
    TipoProductoDto? GetTipo(int id);

    [OperationContract(Action = "http://tempuri.org/CreateTipo")]
    TipoProductoDto CreateTipo(TipoProductoDto tipo);

    [OperationContract(Action = "http://tempuri.org/UpdateTipo")]
    TipoProductoDto? UpdateTipo(TipoProductoDto tipo);

    [OperationContract(Action = "http://tempuri.org/DeleteTipo")]
    bool DeleteTipo(int id);

    [OperationContract(Action = "http://tempuri.org/ListProductos")]
    List<ProductoDto> ListProductos();

    [OperationContract(Action = "http://tempuri.org/GetProducto")]
    ProductoDto? GetProducto(int id);

    [OperationContract(Action = "http://tempuri.org/CreateProducto")]
    ProductoDto CreateProducto(ProductoDto producto);

    [OperationContract(Action = "http://tempuri.org/UpdateProducto")]
    ProductoDto? UpdateProducto(ProductoDto producto);

    [OperationContract(Action = "http://tempuri.org/DeleteProducto")]
    bool DeleteProducto(int id);
}
