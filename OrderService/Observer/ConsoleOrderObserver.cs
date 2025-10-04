using Shared;

namespace OrderService.Observer
{
    /// <summary>
    /// Observador que notifica por consola cuando se crea una orden.
    /// </summary>
    public class ConsoleOrderObserver : IOrderObserver
    {
        public void Notify(OrderDto order)
        {
            Console.WriteLine($"[Notificación] Se ha creado la orden #{order.Id} para el cliente '{order.Cliente}' con estado '{order.Estado}' y total {order.Total:C}.");
        }
    }
}