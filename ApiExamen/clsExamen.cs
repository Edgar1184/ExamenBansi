using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Net.Http;
using System.Text;

namespace ApiExamen
{
    /// <summary>
    /// Implementa conmutación entre acceso directo a base de datos
    /// mediante Stored Procedures (ADO.NET) y consumo de Web API REST.
    /// </summary>
    /// <remarks>
    /// Para cambiar el modo de operación usar la propiedad <see cref="UsarWebService"/>.
    /// true  = consume el WebService WsApiExamen vía HTTP.
    /// false = ejecuta Stored Procedures directamente contra SQL Server.
    /// </remarks>
    public class clsExamen
    {
        /// <summary>
        /// Indica el modo de acceso a datos que utilizará la clase.
        /// <c>true</c>  para consumir el WebService REST.
        /// <c>false</c> para ejecutar Stored Procedures directamente.
        /// </summary>
        public bool UsarWebService { get; set; } = false;

        /// <summary>
        /// Cadena de conexión para la instancia local de SQL Server Express.
        /// Utiliza autenticación de Windows (Integrated Security).
        /// </summary>
        private string _connectionString =
            "Server=.\\SQLEXPRESS;Database=BdiExamen;Integrated Security=True;";

        /// <summary>
        /// URL base donde se encuentra hosteada la Web API.
        /// Debe coincidir con el puerto configurado en WsApiExamen.
        /// </summary>
        private string _urlWebService =
            "http://localhost:5291";

        // ─────────────────────────────────────────
        // Constantes de nombres de Stored Procedures
        // ─────────────────────────────────────────
        private const string SP_AGREGAR = "spAgregar";
        private const string SP_ACTUALIZAR = "spActualizar";
        private const string SP_ELIMINAR = "spEliminar";
        private const string SP_CONSULTAR = "spConsultar";

        // ─────────────────────────────────────────
        // AGREGAR
        // ─────────────────────────────────────────

        /// <summary>
        /// Agrega un nuevo registro de examen a la base de datos.
        /// Valida los datos de entrada antes de proceder a cualquier capa de persistencia.
        /// Delega la operación al método correspondiente según <see cref="UsarWebService"/>.
        /// </summary>
        /// <param name="id">Identificador único del examen. Debe ser mayor a cero.</param>
        /// <param name="nombre">Nombre del examen. No puede estar vacío ni superar 100 caracteres.</param>
        /// <param name="descripcion">Descripción del examen. No puede estar vacía ni superar 255 caracteres.</param>
        /// <returns>
        /// <see cref="RespuestaSimple"/> con <c>Exito = true</c> y mensaje de confirmación,
        /// o <c>Exito = false</c> con la descripción del error ocurrido.
        /// </returns>
        public RespuestaSimple AgregarExamen(int id, string nombre, string descripcion)
        {
            var validacion = Validar(id, nombre, descripcion);
            if (validacion != null)
            {
                Logger.LogError("AgregarExamen", validacion.Descripcion);
                return validacion;
            }

            if (UsarWebService)
                return AgregarViaWebService(id, nombre, descripcion);
            else
                return AgregarViaSP(id, nombre, descripcion);
        }

        /// <summary>
        /// Ejecuta la inserción de un registro invocando el Stored Procedure <c>spAgregar</c>
        /// mediante ADO.NET con parámetros de salida para control de errores en base de datos.
        /// </summary>
        /// <param name="idExamen">Identificador único del examen a insertar.</param>
        /// <param name="nombre">Nombre del examen.</param>
        /// <param name="descripcion">Descripción del examen.</param>
        /// <returns>
        /// <see cref="RespuestaSimple"/> construida a partir de los parámetros OUTPUT del SP.
        /// </returns>
        private RespuestaSimple AgregarViaSP(int idExamen, string nombre, string descripcion)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand(SP_AGREGAR, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idExamen", idExamen);
                    cmd.Parameters.AddWithValue("@Nombre", nombre);
                    cmd.Parameters.AddWithValue("@Descripcion", descripcion);

                    var paramCodigo = new SqlParameter("@CodigoRetorno", SqlDbType.Int)
                    { Direction = ParameterDirection.Output };
                    var paramDesc = new SqlParameter("@DescRetorno", SqlDbType.VarChar, 255)
                    { Direction = ParameterDirection.Output };

                    cmd.Parameters.Add(paramCodigo);
                    cmd.Parameters.Add(paramDesc);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    var exito = (int)paramCodigo.Value == 0;
                    var descripcionRetorno = paramDesc.Value.ToString();

                    if (exito)
                        Logger.LogInfo("AgregarViaSP", "Registro insertado con Id: " + idExamen);
                    else
                        Logger.LogError("AgregarViaSP", "SP retornó error para Id " + idExamen + ": " + descripcionRetorno);

                    return new RespuestaSimple { Exito = exito, Descripcion = descripcionRetorno };
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("AgregarViaSP", ex.Message);
                return new RespuestaSimple { Exito = false, Descripcion = "Error: " + ex.Message };
            }
        }

        /// <summary>
        /// Ejecuta la inserción de un registro mediante una petición HTTP POST al WebService,
        /// serializando el objeto <see cref="ExamenModel"/> a formato JSON en el cuerpo de la petición.
        /// </summary>
        /// <param name="idExamen">Identificador único del examen a insertar.</param>
        /// <param name="nombre">Nombre del examen.</param>
        /// <param name="descripcion">Descripción del examen.</param>
        /// <returns>
        /// <see cref="RespuestaSimple"/> deserializada desde la respuesta JSON del WebService.
        /// </returns>
        private RespuestaSimple AgregarViaWebService(int idExamen, string nombre, string descripcion)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    var body = JsonConvert.SerializeObject(
                        new ExamenModel { idExamen = idExamen, Nombre = nombre, Descripcion = descripcion });

                    var content = new StringContent(body, Encoding.UTF8, "application/json");
                    var response = client.PostAsync(_urlWebService + "/api/examen/agregar", content).Result;
                    var json = response.Content.ReadAsStringAsync().Result;

                    var resultado = JsonConvert.DeserializeObject<RespuestaSimple>(json);

                    if (resultado.Exito)
                        Logger.LogInfo("AgregarViaWebService", "Registro insertado vía WS con Id: " + idExamen);
                    else
                        Logger.LogError("AgregarViaWebService", "WS retornó error para Id " + idExamen + ": " + resultado.Descripcion);

                    return resultado;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("AgregarViaWebService", ex.Message);
                return new RespuestaSimple { Exito = false, Descripcion = "Error: " + ex.Message };
            }
        }

        // ─────────────────────────────────────────
        // ACTUALIZAR
        // ─────────────────────────────────────────

        /// <summary>
        /// Modifica un registro existente de examen en la base de datos.
        /// Valida los datos de entrada antes de proceder.
        /// Delega la operación al método correspondiente según <see cref="UsarWebService"/>.
        /// </summary>
        /// <param name="id">Identificador del registro a modificar. Debe existir en la base de datos.</param>
        /// <param name="nombre">Nuevo nombre del examen.</param>
        /// <param name="descripcion">Nueva descripción del examen.</param>
        /// <returns>
        /// <see cref="RespuestaSimple"/> con <c>Exito = true</c> si se actualizó correctamente,
        /// o <c>Exito = false</c> con la descripción del error.
        /// </returns>
        public RespuestaSimple ActualizarExamen(int id, string nombre, string descripcion)
        {
            var validacion = Validar(id, nombre, descripcion);
            if (validacion != null)
            {
                Logger.LogError("ActualizarExamen", validacion.Descripcion);
                return validacion;
            }

            if (UsarWebService)
                return ActualizarViaWebService(id, nombre, descripcion);
            else
                return ActualizarViaSP(id, nombre, descripcion);
        }

        /// <summary>
        /// Ejecuta la actualización de un registro invocando el Stored Procedure <c>spActualizar</c>
        /// mediante ADO.NET. Retorna error si el registro no existe.
        /// </summary>
        /// <param name="idExamen">Identificador del registro a actualizar.</param>
        /// <param name="nombre">Nuevo nombre del examen.</param>
        /// <param name="descripcion">Nueva descripción del examen.</param>
        /// <returns>
        /// <see cref="RespuestaSimple"/> construida a partir de los parámetros OUTPUT del SP.
        /// </returns>
        private RespuestaSimple ActualizarViaSP(int idExamen, string nombre, string descripcion)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand(SP_ACTUALIZAR, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idExamen", idExamen);
                    cmd.Parameters.AddWithValue("@Nombre", nombre);
                    cmd.Parameters.AddWithValue("@Descripcion", descripcion);

                    var paramCodigo = new SqlParameter("@CodigoRetorno", SqlDbType.Int)
                    { Direction = ParameterDirection.Output };
                    var paramDesc = new SqlParameter("@DescRetorno", SqlDbType.VarChar, 255)
                    { Direction = ParameterDirection.Output };

                    cmd.Parameters.Add(paramCodigo);
                    cmd.Parameters.Add(paramDesc);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    var exito = (int)paramCodigo.Value == 0;
                    var descripcionRetorno = paramDesc.Value.ToString();

                    if (exito)
                        Logger.LogInfo("ActualizarViaSP", "Registro actualizado con Id: " + idExamen);
                    else
                        Logger.LogError("ActualizarViaSP", "SP retornó error para Id " + idExamen + ": " + descripcionRetorno);

                    return new RespuestaSimple { Exito = exito, Descripcion = descripcionRetorno };
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("ActualizarViaSP", ex.Message);
                return new RespuestaSimple { Exito = false, Descripcion = "Error: " + ex.Message };
            }
        }

        /// <summary>
        /// Ejecuta la actualización de un registro mediante una petición HTTP PUT al WebService,
        /// enviando el objeto <see cref="ExamenModel"/> serializado como JSON.
        /// </summary>
        /// <param name="idExamen">Identificador del registro a actualizar.</param>
        /// <param name="nombre">Nuevo nombre del examen.</param>
        /// <param name="descripcion">Nueva descripción del examen.</param>
        /// <returns>
        /// <see cref="RespuestaSimple"/> deserializada desde la respuesta JSON del WebService.
        /// </returns>
        private RespuestaSimple ActualizarViaWebService(int idExamen, string nombre, string descripcion)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    var body = JsonConvert.SerializeObject(
                        new ExamenModel { idExamen = idExamen, Nombre = nombre, Descripcion = descripcion });

                    var content = new StringContent(body, Encoding.UTF8, "application/json");
                    var response = client.PutAsync(_urlWebService + "/api/examen/actualizar", content).Result;
                    var json = response.Content.ReadAsStringAsync().Result;

                    var resultado = JsonConvert.DeserializeObject<RespuestaSimple>(json);

                    if (resultado.Exito)
                        Logger.LogInfo("ActualizarViaWebService", "Registro actualizado vía WS con Id: " + idExamen);
                    else
                        Logger.LogError("ActualizarViaWebService", "WS retornó error para Id " + idExamen + ": " + resultado.Descripcion);

                    return resultado;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("ActualizarViaWebService", ex.Message);
                return new RespuestaSimple { Exito = false, Descripcion = "Error: " + ex.Message };
            }
        }

        // ─────────────────────────────────────────
        // ELIMINAR
        // ─────────────────────────────────────────

        /// <summary>
        /// Elimina un registro de examen de la base de datos por su identificador.
        /// Valida que el Id sea mayor a cero antes de proceder.
        /// Delega la operación al método correspondiente según <see cref="UsarWebService"/>.
        /// </summary>
        /// <param name="id">Identificador del registro a eliminar. Debe ser mayor a cero.</param>
        /// <returns>
        /// <see cref="RespuestaSimple"/> con <c>Exito = true</c> si se eliminó correctamente,
        /// o <c>Exito = false</c> con la descripción del error.
        /// </returns>
        public RespuestaSimple EliminarExamen(int id)
        {
            if (id <= 0)
            {
                var error = "Error: El Id debe ser mayor a cero.";
                Logger.LogError("EliminarExamen", error);
                return new RespuestaSimple { Exito = false, Descripcion = error };
            }

            if (UsarWebService)
                return EliminarViaWebService(id);
            else
                return EliminarViaSP(id);
        }

        /// <summary>
        /// Ejecuta la eliminación de un registro invocando el Stored Procedure <c>spEliminar</c>
        /// mediante ADO.NET. Retorna error si el registro no existe en la base de datos.
        /// </summary>
        /// <param name="idExamen">Identificador del registro a eliminar.</param>
        /// <returns>
        /// <see cref="RespuestaSimple"/> construida a partir de los parámetros OUTPUT del SP.
        /// </returns>
        private RespuestaSimple EliminarViaSP(int idExamen)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand(SP_ELIMINAR, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idExamen", idExamen);

                    var paramCodigo = new SqlParameter("@CodigoRetorno", SqlDbType.Int)
                    { Direction = ParameterDirection.Output };
                    var paramDesc = new SqlParameter("@DescRetorno", SqlDbType.VarChar, 255)
                    { Direction = ParameterDirection.Output };

                    cmd.Parameters.Add(paramCodigo);
                    cmd.Parameters.Add(paramDesc);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    var exito = (int)paramCodigo.Value == 0;
                    var descripcionRetorno = paramDesc.Value.ToString();

                    if (exito)
                        Logger.LogInfo("EliminarViaSP", "Registro eliminado con Id: " + idExamen);
                    else
                        Logger.LogError("EliminarViaSP", "SP retornó error para Id " + idExamen + ": " + descripcionRetorno);

                    return new RespuestaSimple { Exito = exito, Descripcion = descripcionRetorno };
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("EliminarViaSP", ex.Message);
                return new RespuestaSimple { Exito = false, Descripcion = "Error: " + ex.Message };
            }
        }

        /// <summary>
        /// Ejecuta la eliminación de un registro mediante una petición HTTP DELETE al WebService,
        /// enviando el identificador del registro directamente en la URL.
        /// </summary>
        /// <param name="id">Identificador del registro a eliminar.</param>
        /// <returns>
        /// <see cref="RespuestaSimple"/> deserializada desde la respuesta JSON del WebService.
        /// </returns>
        private RespuestaSimple EliminarViaWebService(int id)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    var response = client.DeleteAsync(
                        _urlWebService + "/api/examen/eliminar/" + id).Result;
                    var json = response.Content.ReadAsStringAsync().Result;

                    var resultado = JsonConvert.DeserializeObject<RespuestaSimple>(json);

                    if (resultado.Exito)
                        Logger.LogInfo("EliminarViaWebService", "Registro eliminado vía WS con Id: " + id);
                    else
                        Logger.LogError("EliminarViaWebService", "WS retornó error para Id " + id + ": " + resultado.Descripcion);

                    return resultado;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("EliminarViaWebService", ex.Message);
                return new RespuestaSimple { Exito = false, Descripcion = "Error: " + ex.Message };
            }
        }

        // ─────────────────────────────────────────
        // CONSULTAR
        // ─────────────────────────────────────────

        /// <summary>
        /// Consulta registros de examen aplicando filtros opcionales por nombre y/o descripción.
        /// Si no se proporcionan filtros retorna todos los registros existentes.
        /// Delega la operación al método correspondiente según <see cref="UsarWebService"/>.
        /// </summary>
        /// <param name="nombre">Filtro parcial por nombre. Si es null o vacío no aplica el filtro.</param>
        /// <param name="descripcion">Filtro parcial por descripción. Si es null o vacío no aplica el filtro.</param>
        /// <returns>
        /// Lista de <see cref="ExamenModel"/> con los registros que cumplen los criterios de búsqueda.
        /// Retorna lista vacía si no hay resultados o si ocurre un error.
        /// </returns>
        public List<ExamenModel> ConsultarExamen(string nombre = null, string descripcion = null)
        {
            Logger.LogInfo("ConsultarExamen",
                string.Format("Consulta iniciada — Nombre: '{0}' Descripcion: '{1}'",
                    nombre ?? "(sin filtro)", descripcion ?? "(sin filtro)"));

            if (UsarWebService)
                return ConsultarViaWebService(nombre, descripcion);
            else
                return ConsultarViaSP(nombre, descripcion);
        }

        /// <summary>
        /// Ejecuta la consulta invocando el Stored Procedure <c>spConsultar</c> mediante ADO.NET.
        /// Utiliza un <see cref="System.Data.SqlClient.SqlDataReader"/> para iterar los resultados
        /// y construir la lista de objetos <see cref="ExamenModel"/>.
        /// </summary>
        /// <param name="nombre">Filtro parcial por nombre. Se envía como DBNull si es null.</param>
        /// <param name="descripcion">Filtro parcial por descripción. Se envía como DBNull si es null.</param>
        /// <returns>Lista de <see cref="ExamenModel"/> con los registros encontrados.</returns>
        private List<ExamenModel> ConsultarViaSP(string nombre, string descripcion)
        {
            var lista = new List<ExamenModel>();
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand(SP_CONSULTAR, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Nombre",
                        (object)nombre ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Descripcion",
                        (object)descripcion ?? DBNull.Value);

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new ExamenModel
                            {
                                idExamen = reader.GetInt32(0),
                                Nombre = reader.GetString(1),
                                Descripcion = reader.GetString(2)
                            });
                        }
                    }
                }

                Logger.LogInfo("ConsultarViaSP", lista.Count + " registro(s) encontrado(s).");
            }
            catch (Exception ex)
            {
                Logger.LogError("ConsultarViaSP", ex.Message);
                lista.Clear();
            }
            return lista;
        }

        /// <summary>
        /// Ejecuta la consulta mediante una petición HTTP GET al WebService,
        /// enviando los parámetros de búsqueda como QueryString en la URL.
        /// </summary>
        /// <param name="nombre">Filtro parcial por nombre. Se omite de la URL si es null o vacío.</param>
        /// <param name="descripcion">Filtro parcial por descripción. Se omite de la URL si es null o vacío.</param>
        /// <returns>
        /// Lista de <see cref="ExamenModel"/> deserializada desde la respuesta JSON del WebService.
        /// Retorna lista vacía si ocurre un error de comunicación.
        /// </returns>
        private List<ExamenModel> ConsultarViaWebService(string nombre, string descripcion)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    var url = _urlWebService + "/api/examen/consultar?";
                    if (!string.IsNullOrEmpty(nombre))
                        url += "nombre=" + nombre + "&";
                    if (!string.IsNullOrEmpty(descripcion))
                        url += "descripcion=" + descripcion;

                    var response = client.GetAsync(url).Result;
                    var json = response.Content.ReadAsStringAsync().Result;

                    var lista = JsonConvert.DeserializeObject<List<ExamenModel>>(json);

                    Logger.LogInfo("ConsultarViaWebService", lista.Count + " registro(s) encontrado(s) vía WS.");

                    return lista;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("ConsultarViaWebService", ex.Message);
                return new List<ExamenModel>();
            }
        }

        // ─────────────────────────────────────────
        // VALIDACIONES
        // ─────────────────────────────────────────

        /// <summary>
        /// Aplica las reglas de negocio para verificar la integridad de los datos
        /// antes de persistirlos en cualquier capa de almacenamiento.
        /// Este método es invocado por todos los orquestadores de escritura.
        /// </summary>
        /// <param name="id">Identificador a validar. Debe ser mayor a cero.</param>
        /// <param name="nombre">Nombre a validar. No puede ser nulo, vacío ni superar 100 caracteres.</param>
        /// <param name="descripcion">Descripción a validar. No puede ser nula, vacía ni superar 255 caracteres.</param>
        /// <returns>
        /// <see cref="RespuestaSimple"/> con el primer error encontrado,
        /// o <c>null</c> si todos los datos son válidos.
        /// </returns>
        private RespuestaSimple Validar(int id, string nombre, string descripcion)
        {
            if (id <= 0)
                return new RespuestaSimple
                {
                    Exito = false,
                    Descripcion = "Error: El Id debe ser mayor a cero."
                };

            if (string.IsNullOrWhiteSpace(nombre))
                return new RespuestaSimple
                {
                    Exito = false,
                    Descripcion = "Error: El Nombre no puede estar vacío."
                };

            if (string.IsNullOrWhiteSpace(descripcion))
                return new RespuestaSimple
                {
                    Exito = false,
                    Descripcion = "Error: La Descripción no puede estar vacía."
                };

            if (nombre.Length > 100)
                return new RespuestaSimple
                {
                    Exito = false,
                    Descripcion = "Error: El Nombre no puede tener más de 100 caracteres."
                };

            if (descripcion.Length > 255)
                return new RespuestaSimple
                {
                    Exito = false,
                    Descripcion = "Error: La Descripción no puede tener más de 255 caracteres."
                };

            return null;
        }
    }
}