using Shared;

namespace OrderService.Observer
{
    /// <summary>
    /// Notificador que mantiene una lista de observadores y propaga eventos.
    /// </summary>
    public class OrderNotifier : IOrderObserver
    {
        private readonly List<IOrderObserver> _observers = new();
        private readonly object _lock = new();

        public void Subscribe(IOrderObserver observer)
        {
            if (observer == null) return;
            lock (_lock)
            {
                if (!_observers.Contains(observer))
                    _observers.Add(observer);
            }
        }

        public void Unsubscribe(IOrderObserver observer)
        {
            if (observer == null) return;
            lock (_lock)
            {
                _observers.Remove(observer);
            }
        }

        public void Notify(OrderDto order)
        {
            List<IOrderObserver> snapshot;
            lock (_lock)
            {
                snapshot = _observers.ToList();
            }
            foreach (var obs in snapshot)
            {
                try { obs.Notify(order); } catch { /* ignorar errores individuales */ }
            }
        }
    }
}
