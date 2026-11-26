using Core.Entities;
using Core.Interfaces;

namespace Core.UseCases
{
    public class EditarProductoUseCase
    {
        private readonly IProductoRepository _productoRepository;

        public EditarProductoUseCase(IProductoRepository productoRepository)
        {
            _productoRepository = productoRepository;
        }

        public void Execute(Producto producto)
        {
            _productoRepository.EditarProducto(producto);
        }




    }
}
