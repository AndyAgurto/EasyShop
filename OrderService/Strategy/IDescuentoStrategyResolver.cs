using Shared;

namespace OrderService.Strategy
{
    /// <summary>
    /// Resolver para obtener la estrategia de descuento en función del tipo de cliente o reglas.
    /// </summary>
    public interface IDescuentoStrategyResolver
    {
        IDescuentoStrategy Resolve(string? tipoCliente, OrderDto order);
    }
}
