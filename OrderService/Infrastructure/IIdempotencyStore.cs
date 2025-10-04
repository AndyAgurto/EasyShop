namespace OrderService.Infrastructure
{
    /// <summary>
    /// Almacén para controlar claves de idempotencia de creación de órdenes.
    /// </summary>
    public interface IIdempotencyStore
    {
        bool TryRegister(string key, out string? message);
    }
}
