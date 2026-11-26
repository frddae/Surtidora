using Core.Entities;

namespace Core.Interfaces
{
    public interface IProductoRepository
    {
        int CrearProducto(Producto producto);
        List<Producto> ObtenerProductos();
        int EditarProducto(Producto producto);
        int EliminarProducto(int productoId);
        List<Producto> ObtenerProductosActivos();
        LoteProducto InsertarLoteProducto(LoteProducto loteProducto);
        List<LoteProducto> ObtenerLoteProductos();
        int EliminarLote(int loteId);
        int EditarLote(LoteProducto loteProducto);
        int InsertarUnidadDeMedida(UnidadDeMedida unidadDeMedida);

        List <UnidadDeMedida> ObtenerUnidadesDeMedida();


    }
}
