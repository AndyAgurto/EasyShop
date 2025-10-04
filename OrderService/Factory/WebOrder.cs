using Shared;

namespace OrderService.Factory
{
    /// <summary>
    /// Representa una orden realizada desde el canal web.
    /// </summary>
    public class WebOrder : OrderDto
    {
        public WebOrder(OrderDto baseOrder)
        {
            OrderCopyHelper.CopyFrom(baseOrder, this, "Web");

            // Se puede agregar lógica específica para órdenes web aquí
            // Por ejemplo: aplicar descuentos, comisiones, etc.
        }
    }
}
    internal static class OrderCopyHelper
    {
        public static void CopyFrom(OrderDto source, OrderDto target, string canalOverride)
        {
            target.Id = source.Id;
            target.Cliente = source.Cliente;
            target.Canal = canalOverride;
            target.Productos = source.Productos;
            target.Estado = source.Estado;
            target.Total = source.Total;
            target.Subtotal = source.Subtotal;
            target.DescuentoAplicado = source.DescuentoAplicado;
            target.FechaCreacion = source.FechaCreacion;
        }
    }