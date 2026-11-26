using Core.Entities;
using Core.Interfaces;

namespace Core.UseCases
{
    public class EliminarLoteUseCase
    {
        private readonly IProductoRepository _productoRepository;

        public EliminarLoteUseCase(IProductoRepository productoRepository)
        {
            _productoRepository = productoRepository;
        }
        public void Execute(int loteId)
        {
            _productoRepository.EliminarLote(loteId);
        }
    }
}
