using Shared;

namespace OrderService.Repositories
{
    /// <summary>
    /// Repositorio en memoria para órdenes de pedido.
    /// </summary>
    public class InMemoryOrderRepository : IRepository<OrderDto>
    {
        private readonly List<OrderDto> _orders = new();

        public IEnumerable<OrderDto> GetAll()
        {
            return _orders;
        }

        public OrderDto? GetById(int id)
        {
            return _orders.FirstOrDefault(o => o.Id == id);
        }

        public void Add(OrderDto order)
        {
            // Asignar Id único si no tiene
            if (order.Id == 0)
                order.Id = _orders.Count > 0 ? _orders.Max(o => o.Id) + 1 : 1;

            _orders.Add(order);
        }

        public bool Update(OrderDto order)
        {
            var existing = GetById(order.Id);
            if (existing == null) return false;

            existing.Cliente = order.Cliente;
            existing.Canal = order.Canal;
            existing.Productos = order.Productos;
            existing.Estado = order.Estado;
            existing.Total = order.Total;
            existing.FechaCreacion = order.FechaCreacion;
            return true;
        }

        public bool Delete(int id)
        {
            var order = GetById(id);
            if (order == null) return false;
            _orders.Remove(order);
            return true;
        }
    }
}