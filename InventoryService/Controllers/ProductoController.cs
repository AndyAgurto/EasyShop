using Microsoft.AspNetCore.Mvc;
using Shared;
using InventoryService.Repositories;

namespace InventoryService.Controllers
{
    /// <summary>
    /// Controlador para gestionar productos en el inventario.
    /// Expone endpoints RESTful para operaciones CRUD y cambio de estado.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ProductoController : ControllerBase
    {
        private readonly IRepository<ProductoDto> _repository;

        /// <summary>
        /// Constructor con inyección de dependencia del repositorio de productos.
        /// </summary>
        /// <param name="repository">Repositorio de productos.</param>
        public ProductoController(IRepository<ProductoDto> repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Obtiene todos los productos del inventario.
        /// </summary>
        /// <returns>Lista de productos en formato JSON.</returns>
        [HttpGet]
        public ActionResult<IEnumerable<ProductoDto>> GetAll()
        {
            return Ok(_repository.GetAll());
        }

        // Eliminado endpoint por Id: ahora solo se trabaja con Código

        /// <summary>
        /// Obtiene un producto por su código.
        /// </summary>
        /// <param name="codigo">Código del producto.</param>
        /// <returns>Producto encontrado o NotFound si no existe.</returns>
        [HttpGet("codigo/{codigo}")]
        public ActionResult<ProductoDto> GetByCodigo(string codigo)
        {
            var producto = _repository.GetAll().FirstOrDefault(p => p.Codigo == codigo);
            if (producto == null)
                return NotFound();
            return Ok(producto);
        }

        /// <summary>
        /// Agrega un nuevo producto al inventario.
        /// </summary>
        /// <param name="producto">Datos del producto a agregar.</param>
        /// <returns>Producto creado con su Id asignado.</returns>
    [HttpPost]
    public ActionResult<ProductoDto> Add([FromBody] ProductoDto producto)
        {
            // Validación automática de datos
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            try
            {
                _repository.Add(producto);
                // Se retorna el recurso creado referenciable por su código
                return CreatedAtAction(nameof(GetByCodigo), new { codigo = producto.Codigo }, producto);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Actualiza los datos de un producto existente.
        /// </summary>
            /// <param name="codigo">Código del producto a actualizar.</param>
        /// <param name="producto">Datos actualizados del producto.</param>
        /// <returns>NoContent si se actualizó, NotFound si no existe.</returns>
    [HttpPut("codigo/{codigo}")]
    public IActionResult Update(string codigo, [FromBody] ProductoDto producto)
        {
            // Validación automática de datos
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Forzar código destino
            producto.Codigo = codigo;
            try
            {
                // Buscar interno por código para obtener Id oculto
                var actual = _repository.GetAll().FirstOrDefault(p => p.Codigo == codigo);
                if (actual == null) return NotFound();
                producto.Id = actual.Id; // mantener Id interno
                var result = _repository.Update(producto);
                if (!result) return NotFound();
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Elimina un producto del inventario por su Id.
        /// </summary>
        /// <param name="codigo">Código del producto a eliminar.</param>
        /// <returns>NoContent si se eliminó, NotFound si no existe.</returns>
        [HttpDelete("codigo/{codigo}")]
        public IActionResult Delete(string codigo)
        {
            var prod = _repository.GetAll().FirstOrDefault(p => p.Codigo == codigo);
            if (prod == null) return NotFound();
            var result = _repository.Delete(prod.Id);
            return result ? NoContent() : NotFound();
        }

        /// <summary>
        /// Cambia el estado de un producto (por ejemplo, "Vendido" o "En Stock").
        /// </summary>
        /// <param name="codigo">Código del producto.</param>
        /// <param name="nuevoEstado">Nuevo estado a asignar.</param>
        /// <returns>NoContent si se cambió, NotFound si no existe, BadRequest si el repositorio no lo soporta.</returns>
        [HttpPatch("codigo/{codigo}/estado")]
        public IActionResult ChangeEstado(string codigo, [FromBody] string nuevoEstado)
        {
            if (_repository is InMemoryProductRepository repo)
            {
                var prod = _repository.GetAll().FirstOrDefault(p => p.Codigo == codigo);
                if (prod == null) return NotFound();
                var result = repo.ChangeEstado(prod.Id, nuevoEstado);
                if (!result) return NotFound();
                return NoContent();
            }
            return BadRequest("Repositorio no soporta cambio de estado.");
        }

        /// <summary>
        /// Descuenta stock de un producto dado su código.
        /// </summary>
        /// <param name="codigo">Código del producto.</param>
        /// <param name="cantidad">Cantidad a descontar.</param>
        [HttpPatch("{codigo}/descontar-stock")]
    public IActionResult DescontarStock(string codigo, [FromQuery] int cantidad)
        {
            if (cantidad <= 0)
                return BadRequest(new { message = "Cantidad debe ser > 0" });

            var producto = _repository.GetAll().FirstOrDefault(p => p.Codigo == codigo);
            if (producto == null)
                return NotFound(new { message = "Producto no encontrado" });

            if (_repository is InMemoryProductRepository repo)
            {
                var ok = repo.DecrementarStock(producto.Id, cantidad);
                if (!ok)
                    return BadRequest(new { message = "Stock insuficiente" });
                return Ok(new { message = "Stock descontado", codigo = producto.Codigo, restante = producto.Cantidad });
            }
            return BadRequest(new { message = "Repositorio no soporta operación" });
        }
    }
}