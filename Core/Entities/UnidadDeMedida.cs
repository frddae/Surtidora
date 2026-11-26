
using System.Text.Json.Serialization;


namespace Core.Entities
{
    public class UnidadDeMedida
    {
        [JsonPropertyName("idUnidadDeMedida")]
        public int IdUnidadDeMedida { get; set; }

        [JsonPropertyName("Unidad")]
        public string? Unidad { get; set; }

    }
}
