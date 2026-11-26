using Core.Entities;
using Core.Interfaces;

namespace Core.UseCases
{
    public class ObtenerUnidadesDeMedidaUseCase
    {
        private readonly IProductoRepository _productoRepository;
        public ObtenerUnidadesDeMedidaUseCase(IProductoRepository productoRepository)
        {
            _productoRepository = productoRepository;
        }
        public List<UnidadDeMedida> Execute()
        {
            return _productoRepository.ObtenerUnidadesDeMedida();
        }
    }
}
