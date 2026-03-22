using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ApiExamen;

namespace FrontExamen
{
    /// <summary>
    /// Formulario principal del sistema de mantenimiento de catálogo.
    /// Consume la librería ApiExamen.dll para realizar operaciones CRUD
    /// sobre la tabla tblExamen, con soporte para Stored Procedures y WebService.
    /// </summary>
    public partial class Form1 : Form
    {
        /// <summary>
        /// Instancia de la clase de negocio que gestiona el acceso a datos.
        /// </summary>
        private clsExamen _api = new clsExamen();

        /// <summary>
        /// Contador de operaciones realizadas en la sesión actual.
        /// </summary>
        private int _totalOperaciones = 0;

        public Form1()
        {
            InitializeComponent();
        }

        // ─────────────────────────────────────────
        // CARGA DEL FORM
        // ─────────────────────────────────────────

        /// <summary>
        /// Al cargar el formulario verifica la conexión y consulta los registros existentes.
        /// </summary>
        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        // ─────────────────────────────────────────
        // AGREGAR
        // ─────────────────────────────────────────

        /// <summary>
        /// Ejecuta la operación de inserción usando los datos del formulario.
        /// </summary>
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            _api.UsarWebService = chkWebService.Checked;

            if (!ValidarCampos()) return;

            var resultado = _api.AgregarExamen(
                int.Parse(txtId.Text.Trim()),
                txtNombre.Text.Trim(),
                txtDescripcion.Text.Trim());

            MostrarMensaje(resultado.Exito, resultado.Descripcion);
            AgregarHistorial(resultado.Exito, "AGREGAR", resultado.Descripcion);
            ActualizarStatusBar(resultado.Exito ? "Registro agregado" : "Error al agregar");

            if (resultado.Exito)
            {
                LimpiarCampos();
                EjecutarConsulta();
                _totalOperaciones++;
                ActualizarTitulo();
            }
        }

        // ─────────────────────────────────────────
        // ACTUALIZAR
        // ─────────────────────────────────────────

        /// <summary>
        /// Ejecuta la operación de actualización sobre el registro con el Id indicado.
        /// </summary>
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            _api.UsarWebService = chkWebService.Checked;

            if (!ValidarCampos()) return;

            var resultado = _api.ActualizarExamen(
                int.Parse(txtId.Text.Trim()),
                txtNombre.Text.Trim(),
                txtDescripcion.Text.Trim());

            MostrarMensaje(resultado.Exito, resultado.Descripcion);
            AgregarHistorial(resultado.Exito, "ACTUALIZAR", resultado.Descripcion);
            ActualizarStatusBar(resultado.Exito ? "Registro actualizado" : "Error al actualizar");

            if (resultado.Exito)
            {
                EjecutarConsulta();
                _totalOperaciones++;
                ActualizarTitulo();
            }
        }

        // ─────────────────────────────────────────
        // ELIMINAR
        // ─────────────────────────────────────────

        /// <summary>
        /// Solicita confirmación y ejecuta la eliminación del registro con el Id indicado.
        /// </summary>
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            _api.UsarWebService = chkWebService.Checked;

            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MostrarMensaje(false, "Error: Debes ingresar un Id para eliminar.");
                return;
            }

            var confirmacion = MessageBox.Show(
                "¿Estás seguro de eliminar el registro con Id " + txtId.Text + "?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmacion == DialogResult.No) return;

            var resultado = _api.EliminarExamen(int.Parse(txtId.Text.Trim()));

            MostrarMensaje(resultado.Exito, resultado.Descripcion);
            AgregarHistorial(resultado.Exito, "ELIMINAR", resultado.Descripcion);
            ActualizarStatusBar(resultado.Exito ? "Registro eliminado" : "Error al eliminar");

            if (resultado.Exito)
            {
                LimpiarCampos();
                EjecutarConsulta();
                _totalOperaciones++;
                ActualizarTitulo();
            }
        }

        // ─────────────────────────────────────────
        // CONSULTAR
        // ─────────────────────────────────────────

        /// <summary>
        /// Ejecuta la consulta con los filtros opcionales ingresados en el formulario.
        /// </summary>
        private void btnConsultar_Click(object sender, EventArgs e)
        {
            _api.UsarWebService = chkWebService.Checked;
            EjecutarConsulta();
        }

        /// <summary>
        /// Método reutilizable que ejecuta la consulta y actualiza el DataGrid.
        /// </summary>
        private void EjecutarConsulta()
        {
            var lista = _api.ConsultarExamen(
                txtNombre.Text.Trim(),
                txtDescripcion.Text.Trim());

            dgvResultados.DataSource = lista;
            ColorearFilas();

            lblGridTitulo.Text = "RESULTADOS — " + lista.Count + " registro(s) encontrado(s)";

            MostrarMensaje(true, "Consulta realizada. " + lista.Count + " registro(s) encontrado(s).");
            AgregarHistorial(true, "CONSULTAR", lista.Count + " registro(s) encontrado(s).");
            ActualizarStatusBar("Consulta completada");
        }

        // ─────────────────────────────────────────
        // LIMPIAR
        // ─────────────────────────────────────────

        /// <summary>
        /// Limpia todos los campos del formulario y el mensaje de estado.
        /// </summary>
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            lblMensaje.Text = "";
            ActualizarStatusBar("Formulario limpiado");
        }

        // ─────────────────────────────────────────
        // CLIC EN FILA DEL DATAGRID
        // ─────────────────────────────────────────

        /// <summary>
        /// Al hacer clic en una fila del DataGrid llena automáticamente los campos del formulario.
        /// </summary>
        private void dgvResultados_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var fila = dgvResultados.Rows[e.RowIndex];
                txtId.Text = fila.Cells["idExamen"].Value.ToString();
                txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
                txtDescripcion.Text = fila.Cells["Descripcion"].Value.ToString();
            }
        }

        // ─────────────────────────────────────────
        // CAMBIO DE MODO (SP / WEBSERVICE)
        // ─────────────────────────────────────────

        /// <summary>
        /// Actualiza la barra de estado cuando el usuario cambia el modo de operación.
        /// </summary>
        private void chkWebService_CheckedChanged(object sender, EventArgs e)
        {
            var modo = chkWebService.Checked ? "Modo: WebService" : "Modo: Stored Procedures";
            lblModo.Text = modo;
            lblModo.ForeColor = chkWebService.Checked
                ? Color.FromArgb(253, 126, 20)
                : Color.FromArgb(0, 123, 255);

            AgregarHistorial(true, "MODO", modo);
        }

        // ─────────────────────────────────────────
        // HABILITAR/DESHABILITAR BOTONES
        // ─────────────────────────────────────────

        /// <summary>
        /// Habilita o deshabilita los botones Actualizar y Eliminar según si hay un Id ingresado.
        /// </summary>
        private void txtId_TextChanged(object sender, EventArgs e)
        {
            bool tieneId = !string.IsNullOrWhiteSpace(txtId.Text);
            btnActualizar.Enabled = tieneId;
            btnEliminar.Enabled = tieneId;
        }

        // ─────────────────────────────────────────
        // COLOREAR FILAS PARES E IMPARES
        // ─────────────────────────────────────────

        /// <summary>
        /// Aplica colores alternos a las filas del DataGrid para mejorar la legibilidad.
        /// Filas pares en azul claro, filas impares en blanco.
        /// </summary>
        private void ColorearFilas()
        {
            foreach (DataGridViewRow row in dgvResultados.Rows)
            {
                row.DefaultCellStyle.BackColor = row.Index % 2 == 0
                    ? Color.FromArgb(232, 244, 255)
                    : Color.White;
            }
        }

        // ─────────────────────────────────────────
        // MOSTRAR MENSAJE
        // ─────────────────────────────────────────

        /// <summary>
        /// Muestra un mensaje de éxito (verde) o error (rojo) en el label de mensajes.
        /// </summary>
        /// <param name="exito">true para mensaje verde, false para mensaje rojo.</param>
        /// <param name="mensaje">Texto del mensaje a mostrar.</param>
        private void MostrarMensaje(bool exito, string mensaje)
        {
            lblMensaje.Text = exito ? "✔  " + mensaje : "✘  " + mensaje;
            lblMensaje.ForeColor = exito
                ? Color.FromArgb(40, 167, 69)
                : Color.FromArgb(220, 53, 69);
        }

        // ─────────────────────────────────────────
        // AGREGAR AL HISTORIAL
        // ─────────────────────────────────────────

        /// <summary>
        /// Agrega una entrada al ListBox de historial con hora, ícono y descripción.
        /// </summary>
        /// <param name="exito">true para entrada verde, false para entrada roja.</param>
        /// <param name="operacion">Nombre de la operación realizada.</param>
        /// <param name="detalle">Descripción del resultado.</param>
        private void AgregarHistorial(bool exito, string operacion, string detalle)
        {
            var icono = exito ? "[OK]" : "[ERROR]";
            var entrada = string.Format("[{0}] {1,-10} {2} — {3}",
                DateTime.Now.ToString("HH:mm:ss"),
                icono,
                operacion,
                detalle);

            lstHistorial.Items.Insert(0, entrada);
        }

        // ─────────────────────────────────────────
        // ACTUALIZAR STATUS BAR
        // ─────────────────────────────────────────

        /// <summary>
        /// Actualiza el texto de estado y la hora de la última operación en la barra de estado.
        /// </summary>
        /// <param name="mensaje">Mensaje de estado a mostrar.</param>
        private void ActualizarStatusBar(string mensaje)
        {
            lblEstado.Text = "✔ " + mensaje;
            lblHora.Text = "Última operación: " + DateTime.Now.ToString("HH:mm:ss");
        }

        // ─────────────────────────────────────────
        // ACTUALIZAR TÍTULO
        // ─────────────────────────────────────────

        /// <summary>
        /// Actualiza el título del formulario mostrando el total de operaciones de la sesión.
        /// </summary>
        private void ActualizarTitulo()
        {
            this.Text = "Examen Bansi — Mantenimiento de Catálogo | Operaciones en sesión: "
                        + _totalOperaciones;
        }

        // ─────────────────────────────────────────
        // VALIDAR CAMPOS
        // ─────────────────────────────────────────

        /// <summary>
        /// Valida que los campos obligatorios del formulario estén correctamente llenados.
        /// </summary>
        /// <returns>true si todos los campos son válidos, false en caso contrario.</returns>
        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MostrarMensaje(false, "Error: El campo Id es obligatorio.");
                return false;
            }

            int id;
            if (!int.TryParse(txtId.Text.Trim(), out id))
            {
                MostrarMensaje(false, "Error: El Id debe ser un número entero.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MostrarMensaje(false, "Error: El campo Nombre es obligatorio.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                MostrarMensaje(false, "Error: El campo Descripción es obligatorio.");
                return false;
            }

            return true;
        }

        // ─────────────────────────────────────────
        // LIMPIAR CAMPOS
        // ─────────────────────────────────────────

        /// <summary>
        /// Vacía todos los campos de captura del formulario.
        /// </summary>
        private void LimpiarCampos()
        {
            txtId.Text = "";
            txtNombre.Text = "";
            txtDescripcion.Text = "";
        }
    }
}