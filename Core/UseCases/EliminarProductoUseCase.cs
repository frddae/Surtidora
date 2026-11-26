using Core.Entities;
using Core.Interfaces;

namespace Core.UseCases
{
    public class EliminarProductoUseCase
    {
        private readonly IProductoRepository _productoRepository;

        public EliminarProductoUseCase(IProductoRepository productoRepository)
        {
            _productoRepository = productoRepository;
        }

        public void Execute(int productoId)
        {
            _productoRepository.EliminarProducto(productoId);
        }
    }
}
