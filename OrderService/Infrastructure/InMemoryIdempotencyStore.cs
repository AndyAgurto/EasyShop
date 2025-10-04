using System.Collections.Concurrent;

namespace OrderService.Infrastructure
{
    /// <summary>
    /// Implementación en memoria (no persistente) del almacén de idempotencia.
    /// </summary>
    public class InMemoryIdempotencyStore : IIdempotencyStore
    {
        private readonly ConcurrentDictionary<string, byte> _keys = new();
        public bool TryRegister(string key, out string? message)
        {
            if (string.IsNullOrWhiteSpace(key)) { message = "Idempotency-Key vacío"; return false; }
            if (!_keys.TryAdd(key.Trim().ToLower(), 0))
            {
                message = "Solicitud duplicada (Idempotency-Key ya usado)";
                return false;
            }
            message = null;
            return true;
        }
    }
}
