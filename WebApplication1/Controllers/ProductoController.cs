using Core.Entities;
using Core.UseCases;
using Microsoft.AspNetCore.Mvc;

namespace SurtidoraApi.Controllers
{
    [Route("api/[Controller]")]
    [ApiController]

    public class ProductosController : ControllerBase
    {
        private readonly ObtenerProductosUseCase _obtenerProductosUseCase;
        private readonly ObtenerProductoActivossUseCase _obtenerProductoActivossUseCase;
        private readonly InsertarLoteUseCase _insertarLoteUseCase;
        private readonly ObtenerLoteProductosUseCase _obtenerLoteProductosUseCase;
        private readonly CrearProductoUseCase _crearProductoUseCase;
        private readonly InsertarUnidadDeMedidaUseCase _insertarUnidadDeMedidaUseCase;
        private readonly ObtenerUnidadesDeMedidaUseCase _obtenerUnidadesDeMedidaUseCase;
        private readonly EditarProductoUseCase _editarProductoUseCase;
        private readonly EliminarProductoUseCase _eliminarProductoUseCase;
        private readonly EliminarLoteUseCase _eliminarLoteUseCase;
        private readonly EditarLoteUseCase _editarLoteUseCase;


        public ProductosController(ObtenerProductosUseCase obtenerProductosUseCase, ObtenerProductoActivossUseCase obtenerProductoActivossUseCase,
                InsertarLoteUseCase insertarLoteUseCase, ObtenerLoteProductosUseCase obtenerLoteProductosUseCase, CrearProductoUseCase crearProductoUseCase, 
                InsertarUnidadDeMedidaUseCase insertarUnidadDeMedidaUseCase, ObtenerUnidadesDeMedidaUseCase obtenerUnidadesDeMedidaUseCase, EditarProductoUseCase editarProductoUseCase,
                EliminarProductoUseCase eliminarProductoUseCase, EliminarLoteUseCase eliminarLoteUseCase, EditarLoteUseCase editarLoteUseCase)
        {
            _obtenerProductosUseCase = obtenerProductosUseCase;
            _obtenerProductoActivossUseCase = obtenerProductoActivossUseCase;
            _obtenerLoteProductosUseCase = obtenerLoteProductosUseCase;
            _insertarLoteUseCase = insertarLoteUseCase;
            _crearProductoUseCase = crearProductoUseCase;
            _insertarUnidadDeMedidaUseCase = insertarUnidadDeMedidaUseCase;
            _obtenerUnidadesDeMedidaUseCase = obtenerUnidadesDeMedidaUseCase;
            _editarProductoUseCase = editarProductoUseCase;
            _eliminarProductoUseCase = eliminarProductoUseCase;
            _eliminarLoteUseCase = eliminarLoteUseCase;
            _editarLoteUseCase = editarLoteUseCase;
        }


        [HttpPut]
        [Route("EditarProducto")]
        public IActionResult EditarProducto(Producto producto)
        {
            try
            {
                _editarProductoUseCase.Execute(producto);
                return Ok(producto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "error al editar el producto",
                    message = ex.Message,
                });
            }
        }

        [HttpPut]
        [Route("EliminarProducto")]
        public IActionResult EliminarProducto(int productoId)
        {
            try
            {
                _eliminarProductoUseCase.Execute(productoId);
                return Ok(new { message = "Producto eliminado correctamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "error al eliminar el producto",
                    message = ex.Message,
                });
            }
        }

        [HttpPost]
        [Route("CreateProduct")]

        public IActionResult CreateProduct(Producto producto)
        {
            try
            {
                int id = _crearProductoUseCase.Execute(producto);
                producto.ProductoId = id;
                return Ok(producto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "error al crear el producto",
                    message = ex.Message,
                });
            }
        }

        [HttpGet]
        [Route("GetProducts")]
        public IActionResult GetProducts()
        {
            try
            {
                var productos = _obtenerProductosUseCase.Execute();
                return Ok(productos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "error al obtener los productos",
                    message = ex.Message,
                });
            }
        }
        
        [HttpGet]
        [Route("GetActiveProducts")]
        public IActionResult GetActiveProducts()
        {
            try
            {
                var productos = _obtenerProductoActivossUseCase.Execute();
                return Ok(productos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "error al obtener los productos",
                    message = ex.Message,
                });
            }
        }

        //lotes

        [HttpPut]
        [Route("EditarLote")]
        public IActionResult EditarLoteProducto(LoteProducto loteProducto)
        {
            try
            {
                _editarLoteUseCase.Execute(loteProducto);
                return Ok(loteProducto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "error al editar el lote de productos",
                    message = ex.Message,
                });
            }
        }

        [HttpPut]
        [Route("EliminarLote")]
        public IActionResult EliminarLoteProducto(int loteId)
        {
            try
            {
                _eliminarLoteUseCase.Execute(loteId);
                return Ok(new { message = "Lote de productos eliminado correctamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "error al eliminar el lote de productos",
                    message = ex.Message,
                });
            }
        }

        [HttpPost]
        [Route("CreateLote")]
        public IActionResult CreateLoteProducto(LoteProducto loteProducto)
        {
            try
            {
                var result = _insertarLoteUseCase.Execute(loteProducto);
                return Ok(loteProducto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "error al crear el lote de productos",
                    message = ex.Message,
                });
            }
        }
        [HttpGet]
        [Route("GetLotes")]
        public IActionResult GetLoteProductos()
        {
            try
            {
                var productos = _obtenerLoteProductosUseCase.Execute();
                return Ok(productos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "error al obtener los lotes de productos",
                    message = ex.Message,
                });
            }
        }

        [HttpPost]
        [Route("CreateUnidadDeMedida")]
        public IActionResult CreateUnidadDeMedida(UnidadDeMedida unidadDeMedida)
        {
            try
            {
                var result = _insertarUnidadDeMedidaUseCase.Execute(unidadDeMedida);
                return Ok(unidadDeMedida);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "error al crear la unidad de medida",
                    message = ex.Message,
                });
            }
        }

        [HttpGet]
        [Route("GetUnidadesDeMedida")]
        public IActionResult GetUnidadesDeMedida()
        {
            try
            {
                var unidades = _obtenerUnidadesDeMedidaUseCase.Execute();
                return Ok(unidades);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "error al obtener las unidades de medida",
                    message = ex.Message,
                });
            }
        }

        [HttpPost]
        [Route("InsertarUnidadDeMedida")]
        public IActionResult InsertarUnidadDeMedida(UnidadDeMedida unidadDeMedida)
        {
            try
            {
                int result = _insertarUnidadDeMedidaUseCase.Execute(unidadDeMedida);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "error al insertar la unidad de medida",
                    message = ex.Message,
                });
            }
        }
    }
}