using Shared;

namespace OrderService.Factory
{
    /// <summary>
    /// Representa una orden realizada desde el canal tienda física.
    /// </summary>
    public class StoreOrder : OrderDto
    {
        public StoreOrder(OrderDto baseOrder)
        {
            OrderCopyHelper.CopyFrom(baseOrder, this, "Store");

            // Se puede agregar lógica específica para órdenes de tienda aquí
            // Por ejemplo: aplicar promociones en tienda, etc.
        }
    }
}