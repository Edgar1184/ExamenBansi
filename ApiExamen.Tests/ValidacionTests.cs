using Microsoft.VisualStudio.TestTools.UnitTesting;
using ApiExamen;

namespace ApiExamen.Tests
{
    /// <summary>
    /// Pruebas unitarias para las validaciones de datos de entrada
    /// de la clase clsExamen. No requieren conexión a base de datos.
    /// </summary>
    [TestClass]
    public class ValidacionTests
    {
        private clsExamen _api;

        /// <summary>
        /// Inicializa una instancia limpia de clsExamen antes de cada prueba.
        /// </summary>
        [TestInitialize]
        public void Setup()
        {
            _api = new clsExamen();
        }

        // ─────────────────────────────────────────
        // PRUEBAS DE ID
        // ─────────────────────────────────────────

        [TestMethod]
        [Description("El Id cero debe ser rechazado por la validación.")]
        public void AgregarExamen_IdCero_RetornaError()
        {
            var resultado = _api.AgregarExamen(0, "Nombre válido", "Descripción válida");

            Assert.IsFalse(resultado.Exito);
            StringAssert.Contains(resultado.Descripcion, "Id");
        }

        [TestMethod]
        [Description("Un Id negativo debe ser rechazado por la validación.")]
        public void AgregarExamen_IdNegativo_RetornaError()
        {
            var resultado = _api.AgregarExamen(-5, "Nombre válido", "Descripción válida");

            Assert.IsFalse(resultado.Exito);
            StringAssert.Contains(resultado.Descripcion, "Id");
        }

        // ─────────────────────────────────────────
        // PRUEBAS DE NOMBRE
        // ─────────────────────────────────────────

        [TestMethod]
        [Description("El nombre vacío debe ser rechazado por la validación.")]
        public void AgregarExamen_NombreVacio_RetornaError()
        {
            var resultado = _api.AgregarExamen(1, "", "Descripción válida");

            Assert.IsFalse(resultado.Exito);
            StringAssert.Contains(resultado.Descripcion, "Nombre");
        }

        [TestMethod]
        [Description("El nombre con solo espacios debe ser rechazado.")]
        public void AgregarExamen_NombreSoloEspacios_RetornaError()
        {
            var resultado = _api.AgregarExamen(1, "     ", "Descripción válida");

            Assert.IsFalse(resultado.Exito);
            StringAssert.Contains(resultado.Descripcion, "Nombre");
        }

        [TestMethod]
        [Description("Un nombre de más de 100 caracteres debe ser rechazado.")]
        public void AgregarExamen_NombreMasDe100Caracteres_RetornaError()
        {
            var nombreLargo = new string('A', 101);
            var resultado = _api.AgregarExamen(1, nombreLargo, "Descripción válida");

            Assert.IsFalse(resultado.Exito);
            StringAssert.Contains(resultado.Descripcion, "100");
        }

        [TestMethod]
        [Description("Un nombre de exactamente 100 caracteres debe ser aceptado por la validación.")]
        public void AgregarExamen_NombreExacto100Caracteres_PasaValidacion()
        {
            // Este test verifica solo la validación, no la BD
            // Usamos un id que no existe para que falle en BD no en validación
            _api.UsarWebService = false;
            var nombre100 = new string('A', 100);
            var resultado = _api.AgregarExamen(999999, nombre100, "Descripción válida");

            // Si el error NO es de validación de nombre significa que pasó la validación
            Assert.IsFalse(resultado.Descripcion.Contains("100 caracteres"));
        }

        // ─────────────────────────────────────────
        // PRUEBAS DE DESCRIPCIÓN
        // ─────────────────────────────────────────

        [TestMethod]
        [Description("La descripción vacía debe ser rechazada por la validación.")]
        public void AgregarExamen_DescripcionVacia_RetornaError()
        {
            var resultado = _api.AgregarExamen(1, "Nombre válido", "");

            Assert.IsFalse(resultado.Exito);
            StringAssert.Contains(resultado.Descripcion, "Descripción");
        }

        [TestMethod]
        [Description("Una descripción de más de 255 caracteres debe ser rechazada.")]
        public void AgregarExamen_DescripcionMasDe255Caracteres_RetornaError()
        {
            var descLarga = new string('X', 256);
            var resultado = _api.AgregarExamen(1, "Nombre válido", descLarga);

            Assert.IsFalse(resultado.Exito);
            StringAssert.Contains(resultado.Descripcion, "255");
        }

        // ─────────────────────────────────────────
        // PRUEBAS DE ELIMINAR
        // ─────────────────────────────────────────

        [TestMethod]
        [Description("Eliminar con Id cero debe retornar error.")]
        public void EliminarExamen_IdCero_RetornaError()
        {
            var resultado = _api.EliminarExamen(0);

            Assert.IsFalse(resultado.Exito);
            StringAssert.Contains(resultado.Descripcion, "Id");
        }

        [TestMethod]
        [Description("Eliminar con Id negativo debe retornar error.")]
        public void EliminarExamen_IdNegativo_RetornaError()
        {
            var resultado = _api.EliminarExamen(-1);

            Assert.IsFalse(resultado.Exito);
            StringAssert.Contains(resultado.Descripcion, "Id");
        }

        // ─────────────────────────────────────────
        // PRUEBAS DE ACTUALIZAR
        // ─────────────────────────────────────────

        [TestMethod]
        [Description("Actualizar con Id cero debe retornar error.")]
        public void ActualizarExamen_IdCero_RetornaError()
        {
            var resultado = _api.ActualizarExamen(0, "Nombre", "Descripcion");

            Assert.IsFalse(resultado.Exito);
            StringAssert.Contains(resultado.Descripcion, "Id");
        }

        [TestMethod]
        [Description("Actualizar con nombre vacío debe retornar error.")]
        public void ActualizarExamen_NombreVacio_RetornaError()
        {
            var resultado = _api.ActualizarExamen(1, "", "Descripcion");

            Assert.IsFalse(resultado.Exito);
            StringAssert.Contains(resultado.Descripcion, "Nombre");
        }

        // ─────────────────────────────────────────
        // PRUEBAS DE CONSULTAR
        // ─────────────────────────────────────────

        [TestMethod]
        [Description("Consultar sin filtros no debe lanzar excepciones.")]
        public void ConsultarExamen_SinFiltros_RetornaLista()
        {
            var lista = _api.ConsultarExamen();

            Assert.IsNotNull(lista);
        }

        [TestMethod]
        [Description("Consultar con filtros opcionales no debe lanzar excepciones.")]
        public void ConsultarExamen_ConFiltros_RetornaLista()
        {
            var lista = _api.ConsultarExamen("test", "prueba");

            Assert.IsNotNull(lista);
        }
    }
}