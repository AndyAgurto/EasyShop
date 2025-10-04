using Shared;

namespace OrderService.Strategy
{
    /// <summary>
    /// Estrategia de descuento para clientes VIP.
    /// </summary>
    public class DescuentoClienteVIPStrategy : IDescuentoStrategy
    {
        public decimal CalcularDescuento(OrderDto order)
        {
            // Ejemplo: 10% de descuento para clientes VIP
            return order.Total * 0.10m;
        }
    }
}