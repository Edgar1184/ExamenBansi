using System;
using System.IO;

namespace ApiExamen
{
    /// <summary>
    /// Clase utilitaria para registro de eventos y errores en archivo de texto.
    /// Permite trazabilidad de operaciones sin depender de frameworks externos.
    /// </summary>
    public static class Logger
    {
        private static string _ruta =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "log_examen.txt");

        /// <summary>
        /// Escribe una entrada de error en el archivo de log con fecha y hora.
        /// </summary>
        /// <param name="metodo">Nombre del método donde ocurrió el error.</param>
        /// <param name="error">Mensaje de error a registrar.</param>
        public static void LogError(string metodo, string error)
        {
            try
            {
                var linea = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] ERROR en {metodo}: {error}";
                File.AppendAllText(_ruta, linea + Environment.NewLine);
            }
            catch { }
        }

        /// <summary>
        /// Escribe una entrada informativa en el archivo de log con fecha y hora.
        /// </summary>
        /// <param name="metodo">Nombre del método que ejecutó la operación.</param>
        /// <param name="mensaje">Mensaje informativo a registrar.</param>
        public static void LogInfo(string metodo, string mensaje)
        {
            try
            {
                var linea = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] INFO  en {metodo}: {mensaje}";
                File.AppendAllText(_ruta, linea + Environment.NewLine);
            }
            catch { }
        }
    }
}