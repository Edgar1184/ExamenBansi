using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WsApiExamen.Models;

/**
 * @namespace WsApiExamen.Controllers
 * @brief     Controladores encargados de exponer los Endpoints de la API.
 */
namespace WsApiExamen.Controllers
{
    /**
     * @class   ExamenController
     * @extends ControllerBase
     * @brief   Controlador de API para gestionar las operaciones CRUD de la entidad Examen.
     * @details Proporciona endpoints para agregar, actualizar, eliminar y consultar exámenes 
     * utilizando Entity Framework Core con soporte de transacciones asíncronas.
     */
    [ApiController]
    [Route("api/[controller]")]
    public class ExamenController : ControllerBase
    {
        private readonly ExamenContext _db;

        /**
         * @brief   Constructor con Inyección de Dependencias.
         * @param   db Contexto de base de datos inyectado.
         */
        public ExamenController(ExamenContext db)
        {
            _db = db;
        }

        /// <summary>
        /// Crea un nuevo registro de examen en la base de datos.
        /// </summary>
        /// <param name="examen">Objeto con los datos del examen a insertar.</param>
        /// <returns>Un objeto RespuestaSimple indicando el éxito o fallo de la operación.</returns>
        /// <response code="200">Retorna el estado de la inserción.</response>
        [HttpPost("agregar")]
        public async Task<RespuestaSimple> AgregarExamen([FromBody] Examen examen)
        {
            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                // Validación de existencia previa (Anti-duplicados)
                if (await _db.tblExamen.AnyAsync(e => e.idExamen == examen.idExamen))
                {
                    return new RespuestaSimple
                    {
                        Exito = false,
                        Descripcion = "Error: Ya existe un registro con ese Id."
                    };
                }

                _db.tblExamen.Add(examen);
                await _db.SaveChangesAsync();
                await transaction.CommitAsync();

                return new RespuestaSimple
                {
                    Exito = true,
                    Descripcion = "Registro insertado satisfactoriamente."
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new RespuestaSimple { Exito = false, Descripcion = "Error: " + ex.Message };
            }
        }

        /// <summary>
        /// Actualiza un examen existente filtrado por su identificador.
        /// </summary>
        /// <param name="examen">Datos actualizados del examen.</param>
        /// <returns>Respuesta con el resultado de la actualización.</returns>
        [HttpPut("actualizar")]
        public async Task<RespuestaSimple> ActualizarExamen([FromBody] Examen examen)
        {
            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                var registro = await _db.tblExamen.FindAsync(examen.idExamen);

                if (registro == null)
                {
                    return new RespuestaSimple
                    {
                        Exito = false,
                        Descripcion = "Error: No existe un registro con ese Id."
                    };
                }

                // Mapeo de propiedades
                registro.Nombre = examen.Nombre;
                registro.Descripcion = examen.Descripcion;

                await _db.SaveChangesAsync();
                await transaction.CommitAsync();

                return new RespuestaSimple
                {
                    Exito = true,
                    Descripcion = "Registro actualizado satisfactoriamente."
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new RespuestaSimple { Exito = false, Descripcion = "Error: " + ex.Message };
            }
        }

        /// <summary>
        /// Elimina físicamente un examen de la base de datos mediante su ID.
        /// </summary>
        /// <param name="idExamen">Identificador único del registro a borrar.</param>
        /// <returns>Respuesta confirmando la eliminación.</returns>
        [HttpDelete("eliminar/{idExamen}")]
        public async Task<RespuestaSimple> EliminarExamen(int idExamen)
        {
            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                var registro = await _db.tblExamen.FindAsync(idExamen);

                if (registro == null)
                {
                    return new RespuestaSimple
                    {
                        Exito = false,
                        Descripcion = "Error: No existe un registro con ese Id."
                    };
                }

                _db.tblExamen.Remove(registro);
                await _db.SaveChangesAsync();
                await transaction.CommitAsync();

                return new RespuestaSimple
                {
                    Exito = true,
                    Descripcion = "Registro eliminado satisfactoriamente."
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new RespuestaSimple { Exito = false, Descripcion = "Error: " + ex.Message };
            }
        }

        /// <summary>
        /// Consulta exámenes aplicando filtros opcionales de búsqueda.
        /// </summary>
        /// <param name="nombre">Filtro parcial por nombre (opcional).</param>
        /// <param name="descripcion">Filtro parcial por descripción (opcional).</param>
        /// <returns>Una lista de objetos Examen que coinciden con el criterio.</returns>
        [HttpGet("consultar")]
        public async Task<List<Examen>> ConsultarExamen(
            string nombre = null,
            string descripcion = null)
        {
            // Construcción dinámica de la consulta (IQueryable)
            var query = _db.tblExamen.AsQueryable();

            if (!string.IsNullOrEmpty(nombre))
                query = query.Where(e => e.Nombre.Contains(nombre));

            if (!string.IsNullOrEmpty(descripcion))
                query = query.Where(e => e.Descripcion.Contains(descripcion));

            return await query.ToListAsync();
        }
    }
}