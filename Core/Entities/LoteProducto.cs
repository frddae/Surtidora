using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Core.Entities
{
    public class LoteProducto
    {
        [JsonPropertyName("loteId")]
        public int LoteId { get; set; }

        [JsonPropertyName("fechaRecepcion")]
        public DateTime FechaRecepcion { get; set; }

        [JsonPropertyName("productoId")]
        public int ProductoId { get; set; }

        [JsonPropertyName("codigoLote")]
        public string? CodigoLote { get; set; }

        [JsonPropertyName("fechaVencimiento")]
        public DateTime FechaVencimiento { get; set; }

        [JsonPropertyName("cantidadInicial")]
        public int CantidadInicial { get; set; }

        [JsonPropertyName("estado")]
        public bool Estado { get; set; }

        [JsonPropertyName("stockActual")]
        public int StockActual { get; set; }

        [JsonPropertyName("producto")]
        public string? Producto { get; set; }
   
        [JsonPropertyName("proveedorId")]
        public int ProveedorId { get; set; }

        [JsonPropertyName("presentacion")]
        public string? Presentacion { get; set; }

        [JsonPropertyName("precioUnitario")]
        public decimal? PrecioUnitario { get; set; }

        [JsonPropertyName("proveedor")]
        public string? Proveedor { get; set; }

    }
}
