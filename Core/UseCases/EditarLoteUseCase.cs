using Core.Entities;
using Core.Interfaces;

namespace Core.UseCases
{
    public class EditarLoteUseCase
    {
        private readonly IProductoRepository _productoRepository;

        public EditarLoteUseCase(IProductoRepository productoRepository)
        {
            _productoRepository = productoRepository;
        }

        public void Execute(LoteProducto loteProducto)
        {
            _productoRepository.EditarLote(loteProducto);
        }
    }
}