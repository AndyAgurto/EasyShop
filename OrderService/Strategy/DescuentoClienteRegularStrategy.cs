using Shared;

namespace OrderService.Strategy
{
    /// <summary>
    /// Estrategia de descuento para clientes regulares.
    /// </summary>
    public class DescuentoClienteRegularStrategy : IDescuentoStrategy
    {
        public decimal CalcularDescuento(OrderDto order)
        {
            // Ejemplo: 5% de descuento para clientes regulares
            return order.Total * 0.05m;
        }
    }
}