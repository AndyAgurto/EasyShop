using Shared;

namespace OrderService.Strategy
{
    /// <summary>
    /// Interfaz para la estrategia de cálculo de descuentos.
    /// </summary>
    public interface IDescuentoStrategy
    {
        decimal CalcularDescuento(OrderDto order);
    }
}