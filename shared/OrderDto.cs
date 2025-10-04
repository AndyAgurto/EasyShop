using System.ComponentModel.DataAnnotations;

namespace Shared
{
    /// <summary>
    /// Modelo de transferencia de datos para órdenes de pedido.
    /// </summary>
    public class OrderDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del cliente es obligatorio.")]
        public string Cliente { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe especificar el canal de la orden.")]
        public string Canal { get; set; } = string.Empty; // Ej: "Web", "Store"

        [Required(ErrorMessage = "Debe especificar los productos.")]
        public List<OrderItemDto> Productos { get; set; } = new();

        [Required(ErrorMessage = "El estado de la orden es obligatorio.")]
        public string Estado { get; set; } = "Pendiente"; // Ej: "Pendiente", "Procesada", "Cancelada"

    /// <summary>
    /// Total de la suma de (PrecioUnitario * Cantidad) antes de descuentos.
    /// </summary>
    public decimal Subtotal { get; set; }

    /// <summary>
    /// Descuento monetario aplicado a la orden.
    /// </summary>
    public decimal DescuentoAplicado { get; set; }

    /// <summary>
    /// Total final después de aplicar descuentos.
    /// </summary>
    public decimal Total { get; set; }
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        [Required(ErrorMessage = "El tipo de cliente es obligatorio.")]
        public string TipoCliente { get; set; } = "Regular";
    }

    /// <summary>
    /// Detalle de producto dentro de una orden.
    /// </summary>
    public class OrderItemDto
    {
        [Required]
        public string Codigo { get; set; } = string.Empty;

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor que cero.")]
        public int Cantidad { get; set; }

        [Range(typeof(decimal), "0.01", "79228162514264337593543950335", ErrorMessage = "El precio unitario debe ser positivo.")]
        public decimal PrecioUnitario { get; set; }
    }
}