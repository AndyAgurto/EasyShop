using Shared;

namespace OrderService.Strategy
{
    /// <summary>
    /// Contexto para aplicar la estrategia de descuento.
    /// </summary>
    public class DescuentoContext
    {
        private IDescuentoStrategy _strategy;

        public DescuentoContext(IDescuentoStrategy strategy)
        {
            _strategy = strategy;
        }

        public void SetStrategy(IDescuentoStrategy strategy)
        {
            _strategy = strategy;
        }

        public decimal AplicarDescuento(OrderDto order)
        {
            return _strategy.CalcularDescuento(order);
        }
    }
}