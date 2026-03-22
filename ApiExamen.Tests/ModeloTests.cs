using Microsoft.VisualStudio.TestTools.UnitTesting;
using ApiExamen;

namespace ApiExamen.Tests
{
    /// <summary>
    /// Pruebas unitarias para los modelos de datos ExamenModel y RespuestaSimple.
    /// Verifican que los objetos se inicialicen y asignen correctamente.
    /// </summary>
    [TestClass]
    public class ModeloTests
    {
        [TestMethod]
        [Description("ExamenModel debe poder crearse y asignar propiedades correctamente.")]
        public void ExamenModel_AsignarPropiedades_ValoresCorrectos()
        {
            var modelo = new ExamenModel
            {
                idExamen = 1,
                Nombre = "Examen SQL",
                Descripcion = "Prueba de base de datos"
            };

            Assert.AreEqual(1, modelo.idExamen);
            Assert.AreEqual("Examen SQL", modelo.Nombre);
            Assert.AreEqual("Prueba de base de datos", modelo.Descripcion);
        }

        [TestMethod]
        [Description("RespuestaSimple con Exito true debe tener la propiedad correcta.")]
        public void RespuestaSimple_ExitoTrue_PropiedadCorrecta()
        {
            var respuesta = new RespuestaSimple
            {
                Exito = true,
                Descripcion = "Registro insertado satisfactoriamente."
            };

            Assert.IsTrue(respuesta.Exito);
            Assert.IsNotNull(respuesta.Descripcion);
        }

        [TestMethod]
        [Description("RespuestaSimple con Exito false debe tener la propiedad correcta.")]
        public void RespuestaSimple_ExitoFalse_PropiedadCorrecta()
        {
            var respuesta = new RespuestaSimple
            {
                Exito = false,
                Descripcion = "Error: registro no encontrado."
            };

            Assert.IsFalse(respuesta.Exito);
            StringAssert.Contains(respuesta.Descripcion, "Error");
        }

        [TestMethod]
        [Description("ExamenModel recién creado debe tener valores por defecto.")]
        public void ExamenModel_SinAsignar_ValoresPorDefecto()
        {
            var modelo = new ExamenModel();

            Assert.AreEqual(0, modelo.idExamen);
            Assert.IsNull(modelo.Nombre);
            Assert.IsNull(modelo.Descripcion);
        }
    }
}