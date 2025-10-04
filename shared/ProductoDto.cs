using System.ComponentModel.DataAnnotations;

namespace Shared
{
    /// <summary>
    /// Modelo de transferencia de datos para productos.
    /// </summary>
    public class ProductoDto
    {
        // Id interno (no se expone en JSON para mantener oculto el identificador técnico)
        [System.Text.Json.Serialization.JsonIgnore]
        public int Id { get; set; }

        [Required(ErrorMessage = "El código es obligatorio.")]
        public string Codigo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El tamaño es obligatorio.")]
        public string Size { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción es obligatoria.")]
        public string Descripcion { get; set; } = string.Empty;

        [Range(0, int.MaxValue, ErrorMessage = "La cantidad no puede ser negativa.")]
        public int Cantidad { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "El precio en USD no puede ser negativo.")]
        public decimal PrecioUSD { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "El precio en PEN no puede ser negativo.")]
        public decimal PrecioPEN { get; set; }

        public string Estado { get; set; } = "En Stock";
        public string? Observaciones { get; set; }
    }
}