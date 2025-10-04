using Microsoft.AspNetCore.Mvc;
using Shared;
using OrderService.Repositories;
using OrderService.Factory;
using OrderService.Observer;

namespace OrderService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
    private readonly IRepository<OrderDto> _repository;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly OrderService.Strategy.IDescuentoStrategyResolver _strategyResolver;
    private readonly OrderService.Observer.IOrderObserver _notifier;
    private readonly OrderService.Infrastructure.IIdempotencyStore _idempotencyStore;
    private readonly ILogger<OrderController> _logger;

        public OrderController(
            IRepository<OrderDto> repository,
            IHttpClientFactory httpClientFactory,
            OrderService.Strategy.IDescuentoStrategyResolver strategyResolver,
            OrderService.Observer.IOrderObserver notifier,
            OrderService.Infrastructure.IIdempotencyStore idempotencyStore,
            ILogger<OrderController> logger)
        {
            _repository = repository;
            _httpClientFactory = httpClientFactory;
            _strategyResolver = strategyResolver;
            _notifier = notifier;
            _idempotencyStore = idempotencyStore;
            _logger = logger;
        }

        /// <summary>
        /// Crea una nueva orden de pedido, validando stock en InventoryService.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<OrderDto>> CreateOrder([FromBody] OrderDto order, CancellationToken cancellationToken)
        {
            // Consolidar productos duplicados por código (sumar cantidades y validar precio consistente)
            var grupo = order.Productos
                .GroupBy(p => p.Codigo.Trim())
                .Select(g => new { Codigo = g.Key, Items = g.ToList() })
                .ToList();
            if (grupo.Any(g => g.Items.Count > 1))
            {
                var fusion = new List<OrderItemDto>();
                foreach (var g in grupo)
                {
                    var first = g.Items.First();
                    // Validar que todos los precios sean iguales para el mismo código
                    if (g.Items.Select(i => i.PrecioUnitario).Distinct().Count() > 1)
                    {
                        _logger.LogWarning("Conflicto de precios para código {Codigo}", g.Codigo);
                        return Conflict(new { message = $"Precios inconsistentes para producto {g.Codigo}" });
                    }
                    var totalCantidad = g.Items.Sum(i => i.Cantidad);
                    fusion.Add(new OrderItemDto
                    {
                        Codigo = g.Codigo,
                        Cantidad = totalCantidad,
                        PrecioUnitario = first.PrecioUnitario
                    });
                }
                order.Productos = fusion;
            }
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Modelo inválido para creación de orden: {Errors}", string.Join(";", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
                return BadRequest(ModelState);
            }

            // Idempotencia
            if (Request.Headers.TryGetValue("Idempotency-Key", out var keyValues))
            {
                var key = keyValues.FirstOrDefault();
                if (!_idempotencyStore.TryRegister(key!, out var reason))
                {
                    _logger.LogInformation("Solicitud idempotente rechazada: {Reason} - Key {Key}", reason, key);
                    return Conflict(new { message = reason, key });
                }
            }

            // Validar stock de cada producto consultando InventoryService
            var client = _httpClientFactory.CreateClient("InventoryService");
            foreach (var item in order.Productos)
            {
                if (item.Cantidad <= 0)
                    return BadRequest($"Cantidad inválida para producto {item.Codigo}.");
                if (item.PrecioUnitario <= 0)
                    return BadRequest($"Precio unitario inválido para producto {item.Codigo}.");

                var response = await client.GetAsync($"api/producto/codigo/{item.Codigo}", cancellationToken);
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    return BadRequest($"Producto con código {item.Codigo} no encontrado.");
                if (!response.IsSuccessStatusCode)
                    return StatusCode((int)response.StatusCode, $"Error consultando inventario para {item.Codigo}.");

                var producto = await response.Content.ReadFromJsonAsync<ProductoDto>(cancellationToken: cancellationToken);
                if (producto == null)
                    return StatusCode(502, $"Respuesta inválida del servicio de inventario para {item.Codigo}.");
                if (producto.Cantidad < item.Cantidad)
                    return BadRequest($"Stock insuficiente para el producto {item.Codigo}. Disponible: {producto.Cantidad}");
            }

            // Calcular subtotal
            order.Subtotal = order.Productos.Sum(p => p.PrecioUnitario * p.Cantidad);

            // Determinar la estrategia de descuento según el tipo de cliente
            var descuentoStrategy = _strategyResolver.Resolve(order.TipoCliente, order);
            var descuentoContext = new OrderService.Strategy.DescuentoContext(descuentoStrategy);

            // Calcular el descuento y actualizar el total
            decimal descuento = descuentoContext.AplicarDescuento(order);
            order.DescuentoAplicado = descuento;
            order.Total = order.Subtotal - descuento;

            // Factory Method: crear instancia de orden según canal
            OrderDto nuevaOrden = OrderFactory.Create(order);

            // Guardar orden en memoria
            _repository.Add(nuevaOrden);
            _logger.LogInformation("Orden creada Id {OrderId} Cliente {Cliente} Total {Total}", nuevaOrden.Id, nuevaOrden.Cliente, nuevaOrden.Total);

            // Observer: notificar creación de orden
            _notifier.Notify(nuevaOrden);

            // Intentar descontar stock (best-effort, no bloqueante para respuesta principal)
            _ = Task.Run(async () =>
            {
                var stockClient = _httpClientFactory.CreateClient("InventoryService");
                foreach (var item in order.Productos)
                {
                    try
                    {
                        // Llamada para descontar stock por código
                        var resp = await stockClient.PatchAsync($"api/producto/{item.Codigo}/descontar-stock?cantidad={item.Cantidad}", null);
                        // Podrías loggear si resp.IsSuccessStatusCode == false
                        if (!resp.IsSuccessStatusCode)
                            _logger.LogWarning("Fallo al descontar stock para {Codigo} (Status {Status})", item.Codigo, resp.StatusCode);
                    }
                    catch (Exception ex) { _logger.LogError(ex, "Error al descontar stock asincrónicamente para {Codigo}", item.Codigo); }
                }
            });

            return CreatedAtAction(nameof(GetById), new { id = nuevaOrden.Id }, nuevaOrden);
        }

        /// <summary>
        /// Obtiene una orden por su Id.
        /// </summary>
        [HttpGet("{id}")]
        public ActionResult<OrderDto> GetById(int id)
        {
            var order = _repository.GetById(id);
            if (order == null)
                return NotFound();
            return Ok(order);
        }

        /// <summary>
        /// Obtiene todas las órdenes registradas.
        /// </summary>
        [HttpGet]
        public ActionResult<IEnumerable<OrderDto>> GetAll([FromQuery] string? estado, [FromQuery] string? canal)
        {
            var orders = _repository.GetAll();

            // Filtrar por estado si se proporciona
            if (!string.IsNullOrEmpty(estado))
                orders = orders.Where(o => o.Estado.Equals(estado, StringComparison.OrdinalIgnoreCase));

            // Filtrar por canal si se proporciona
            if (!string.IsNullOrEmpty(canal))
                orders = orders.Where(o => o.Canal.Equals(canal, StringComparison.OrdinalIgnoreCase));

            return Ok(orders);
        }

        /// <summary>
        /// Actualiza el estado de una orden.
        /// </summary>
        [HttpPatch("{id}/estado")]
        public IActionResult UpdateEstado(int id, [FromBody] string nuevoEstado)
        {
            var order = _repository.GetById(id);
            if (order == null)
                return NotFound();
            if (string.IsNullOrWhiteSpace(nuevoEstado))
                return BadRequest("Estado inválido.");

            // Normalizar
            var estadoActual = (order.Estado ?? string.Empty).Trim().ToLower();
            var destino = nuevoEstado.Trim().ToLower();

            // Definir conjunto de estados válidos y transiciones permitidas (máquina de estados simple)
            // Estados posibles: pendiente, procesada, completada, cancelada
            var estadosValidos = new HashSet<string> { "pendiente", "procesada", "completada", "cancelada" };
            if (!estadosValidos.Contains(destino))
                return BadRequest($"Estado destino '{nuevoEstado}' no es válido. Estados permitidos: {string.Join(", ", estadosValidos)}");

            // Mapa de transiciones permitidas
            var transiciones = new Dictionary<string, string[]>
            {
                { "", new [] { "pendiente" } }, // Inicial (orden recién creada puede quedar en 'pendiente')
                { "pendiente", new [] { "procesada", "cancelada" } },
                { "procesada", new [] { "completada", "cancelada" } },
                { "completada", Array.Empty<string>() }, // Terminal
                { "cancelada", Array.Empty<string>() } // Terminal
            };

            if (!transiciones.TryGetValue(estadoActual, out var permitidos))
                return BadRequest($"Estado actual '{order.Estado}' no soportado para transición.");

            if (!permitidos.Contains(destino))
                return Conflict(new
                {
                    message = $"Transición no permitida de '{order.Estado}' a '{nuevoEstado}'.",
                    estadoActual = order.Estado,
                    permitidos = permitidos
                });

            order.Estado = destino;
            var result = _repository.Update(order);
            if (!result)
                return BadRequest("No se pudo persistir el cambio de estado.");
            _logger.LogInformation("Orden {OrderId} transición estado {Anterior} -> {Nuevo}", order.Id, estadoActual, destino);
            return NoContent();
        }
    }
}