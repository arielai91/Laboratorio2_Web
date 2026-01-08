using ActividadSoap.SoapApi.Data;
using ActividadSoap.SoapApi.Dtos;
using ActividadSoap.SoapApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ActividadSoap.SoapApi.Services;

public class ProductoSoapService : IProductoSoapService
{
    private readonly AppDbContext _db;

    public ProductoSoapService(AppDbContext db)
    {
        _db = db;
    }

    public List<TipoProductoDto> ListTipos()
    {
        return _db.TiposProducto
            .OrderBy(t => t.Id)
            .Select(MapTipo)
            .ToList();
    }

    public TipoProductoDto? GetTipo(int id)
    {
        var entity = _db.TiposProducto.FirstOrDefault(t => t.Id == id);
        return entity == null ? null : MapTipo(entity);
    }

    public TipoProductoDto CreateTipo(TipoProductoDto tipo)
    {
        var entity = new TipoProducto
        {
            Tipo = tipo.Tipo
        };

        _db.TiposProducto.Add(entity);
        _db.SaveChanges();
        return MapTipo(entity);
    }

    public TipoProductoDto? UpdateTipo(TipoProductoDto tipo)
    {
        var entity = _db.TiposProducto.FirstOrDefault(t => t.Id == tipo.Id);
        if (entity == null)
        {
            return null;
        }

        entity.Tipo = tipo.Tipo;
        _db.SaveChanges();
        return MapTipo(entity);
    }

    public bool DeleteTipo(int id)
    {
        var entity = _db.TiposProducto.FirstOrDefault(t => t.Id == id);
        if (entity == null)
        {
            return false;
        }

        _db.TiposProducto.Remove(entity);
        _db.SaveChanges();
        return true;
    }

    public List<ProductoDto> ListProductos()
    {
        return _db.Productos
            .AsNoTracking()
            .OrderBy(p => p.Id)
            .Select(MapProducto)
            .ToList();
    }

    public ProductoDto? GetProducto(int id)
    {
        var entity = _db.Productos.FirstOrDefault(p => p.Id == id);
        return entity == null ? null : MapProducto(entity);
    }

    public ProductoDto CreateProducto(ProductoDto producto)
    {
        var entity = new Producto
        {
            IdTipo = producto.IdTipo,
            Descripcion = producto.Descripcion,
            Valor = producto.Valor,
            Costo = producto.Costo
        };

        _db.Productos.Add(entity);
        _db.SaveChanges();
        return MapProducto(entity);
    }

    public ProductoDto? UpdateProducto(ProductoDto producto)
    {
        var entity = _db.Productos.FirstOrDefault(p => p.Id == producto.Id);
        if (entity == null)
        {
            return null;
        }

        entity.IdTipo = producto.IdTipo;
        entity.Descripcion = producto.Descripcion;
        entity.Valor = producto.Valor;
        entity.Costo = producto.Costo;
        _db.SaveChanges();
        return MapProducto(entity);
    }

    public bool DeleteProducto(int id)
    {
        var entity = _db.Productos.FirstOrDefault(p => p.Id == id);
        if (entity == null)
        {
            return false;
        }

        _db.Productos.Remove(entity);
        _db.SaveChanges();
        return true;
    }

    private static TipoProductoDto MapTipo(TipoProducto entity)
    {
        return new TipoProductoDto
        {
            Id = entity.Id,
            Tipo = entity.Tipo
        };
    }

    private static ProductoDto MapProducto(Producto entity)
    {
        return new ProductoDto
        {
            Id = entity.Id,
            IdTipo = entity.IdTipo,
            Descripcion = entity.Descripcion,
            Valor = entity.Valor,
            Costo = entity.Costo
        };
    }
}
