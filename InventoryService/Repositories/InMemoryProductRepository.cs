using Shared;

namespace InventoryService.Repositories
{
    /// <summary>
    /// Repositorio en memoria para productos.
    /// </summary>
    public class InMemoryProductRepository : IRepository<ProductoDto>
    {
        private readonly List<ProductoDto> _productos = new();
        private readonly object _lock = new();

        public IEnumerable<ProductoDto> GetAll()
        {
            lock (_lock)
            {
                return _productos.ToList();
            }
        }

        public ProductoDto? GetById(int id)
        {
            lock (_lock)
            {
                return _productos.FirstOrDefault(p => p.Id == id);
            }
        }

        public void Add(ProductoDto producto)
        {
            lock (_lock)
            {
                if (_productos.Any(p => p.Codigo.Equals(producto.Codigo, StringComparison.OrdinalIgnoreCase)))
                    throw new InvalidOperationException($"El código '{producto.Codigo}' ya existe.");

                if (producto.Id == 0)
                    producto.Id = _productos.Count > 0 ? _productos.Max(p => p.Id) + 1 : 1;
                _productos.Add(producto);
            }
        }

        public bool Update(ProductoDto producto)
        {
            lock (_lock)
            {
                var existing = _productos.FirstOrDefault(p => p.Id == producto.Id);
                if (existing == null) return false;

                // Evitar duplicidad de código al actualizar
                if (_productos.Any(p => p.Id != producto.Id && p.Codigo.Equals(producto.Codigo, StringComparison.OrdinalIgnoreCase)))
                    throw new InvalidOperationException($"Ya existe otro producto con el código '{producto.Codigo}'.");

                existing.Codigo = producto.Codigo;
                existing.Size = producto.Size;
                existing.Descripcion = producto.Descripcion;
                existing.Cantidad = producto.Cantidad;
                existing.PrecioUSD = producto.PrecioUSD;
                existing.PrecioPEN = producto.PrecioPEN;
                existing.Estado = producto.Estado;
                existing.Observaciones = producto.Observaciones;
                return true;
            }
        }

        public bool Delete(int id)
        {
            lock (_lock)
            {
                var producto = _productos.FirstOrDefault(p => p.Id == id);
                if (producto == null) return false;
                _productos.Remove(producto);
                return true;
            }
        }

        /// <summary>
        /// Cambia el estado de un producto (ej. Vendido, En Stock).
        /// </summary>
        public bool ChangeEstado(int id, string nuevoEstado)
        {
            lock (_lock)
            {
                var producto = _productos.FirstOrDefault(p => p.Id == id);
                if (producto == null) return false;
                producto.Estado = nuevoEstado;
                return true;
            }
        }

        /// <summary>
        /// Descuenta stock de un producto. Retorna false si no existe o stock insuficiente.
        /// </summary>
        public bool DecrementarStock(int id, int cantidad)
        {
            if (cantidad <= 0) return false;
            lock (_lock)
            {
                var producto = _productos.FirstOrDefault(p => p.Id == id);
                if (producto == null) return false;
                if (producto.Cantidad < cantidad) return false;
                producto.Cantidad -= cantidad;
                if (producto.Cantidad == 0)
                    producto.Estado = "Sin Stock";
                return true;
            }
        }
    }
}