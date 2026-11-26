using Core.Entities;
using Core.Interfaces;

namespace Core.UseCases
{
    public class InsertarUnidadDeMedidaUseCase
    {
        private readonly IProductoRepository _productoRepository;
        public InsertarUnidadDeMedidaUseCase(IProductoRepository productoRepository)
        {
            _productoRepository = productoRepository;
        }
        public int Execute(UnidadDeMedida unidadDeMedida)
        {
            return _productoRepository.InsertarUnidadDeMedida(unidadDeMedida);
        }
    }
}
