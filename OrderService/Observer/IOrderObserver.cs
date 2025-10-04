using Shared;

namespace OrderService.Observer
{
    /// <summary>
    /// Interfaz para observar eventos relacionados con órdenes de pedido.
    /// </summary>
    public interface IOrderObserver
    {
        /// <summary>
        /// Notifica cuando se crea una nueva orden.
        /// </summary>
        /// <param name="order">Orden creada.</param>
        void Notify(OrderDto order);
    }
}