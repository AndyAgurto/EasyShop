using Shared;

namespace OrderService.Strategy
{
    /// <summary>
    /// Implementación por defecto del resolver de estrategias.
    /// </summary>
    public class DefaultDescuentoStrategyResolver : IDescuentoStrategyResolver
    {
        private readonly IEnumerable<IDescuentoStrategy> _strategies;

        public DefaultDescuentoStrategyResolver(IEnumerable<IDescuentoStrategy> strategies)
        {
            _strategies = strategies;
        }

        public IDescuentoStrategy Resolve(string? tipoCliente, OrderDto order)
        {
            var key = (tipoCliente ?? string.Empty).Trim().ToLower();
            return key switch
            {
                "vip" => _strategies.OfType<DescuentoClienteVIPStrategy>().First(),
                _ => _strategies.OfType<DescuentoClienteRegularStrategy>().First()
            };
        }
    }
}
