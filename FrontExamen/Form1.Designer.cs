namespace FrontExamen
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtId = new System.Windows.Forms.TextBox();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnConsultar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.dgvResultados = new System.Windows.Forms.DataGridView();
            this.lblMensaje = new System.Windows.Forms.Label();
            this.chkWebService = new System.Windows.Forms.CheckBox();
            this.lblId = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.pnlTitulo = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.pnlFormulario = new System.Windows.Forms.Panel();
            this.pnlBotones = new System.Windows.Forms.Panel();
            this.pnlGrid = new System.Windows.Forms.Panel();
            this.lblGridTitulo = new System.Windows.Forms.Label();
            this.lstHistorial = new System.Windows.Forms.ListBox();
            this.lblHistorial = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblEstado = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblSeparador = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblModo = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblSeparador2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblHora = new System.Windows.Forms.ToolStripStatusLabel();

            ((System.ComponentModel.ISupportInitialize)(this.dgvResultados)).BeginInit();
            this.pnlTitulo.SuspendLayout();
            this.pnlFormulario.SuspendLayout();
            this.pnlBotones.SuspendLayout();
            this.pnlGrid.SuspendLayout();
            this.SuspendLayout();

            // ─────────────────────────────────────────
            // PANEL TÍTULO
            // ─────────────────────────────────────────
            this.pnlTitulo.BackColor = System.Drawing.Color.FromArgb(33, 37, 41);
            this.pnlTitulo.Location = new System.Drawing.Point(0, 0);
            this.pnlTitulo.Size = new System.Drawing.Size(900, 70);
            this.pnlTitulo.Controls.Add(this.lblTitulo);
            this.pnlTitulo.Controls.Add(this.lblSubtitulo);

            this.lblTitulo.Text = "EXAMEN BANSI";
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(20, 8);
            this.lblTitulo.Size = new System.Drawing.Size(400, 30);

            this.lblSubtitulo.Text = "Sistema de Mantenimiento de Catálogo";
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(173, 181, 189);
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitulo.Location = new System.Drawing.Point(22, 40);
            this.lblSubtitulo.Size = new System.Drawing.Size(400, 20);

            // ─────────────────────────────────────────
            // PANEL FORMULARIO
            // ─────────────────────────────────────────
            this.pnlFormulario.BackColor = System.Drawing.Color.FromArgb(248, 249, 250);
            this.pnlFormulario.Location = new System.Drawing.Point(10, 80);
            this.pnlFormulario.Size = new System.Drawing.Size(880, 160);
            this.pnlFormulario.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // lblId
            this.lblId.Text = "ID:";
            this.lblId.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblId.ForeColor = System.Drawing.Color.FromArgb(73, 80, 87);
            this.lblId.Location = new System.Drawing.Point(15, 20);
            this.lblId.Size = new System.Drawing.Size(80, 20);

            this.txtId.Location = new System.Drawing.Point(100, 17);
            this.txtId.Size = new System.Drawing.Size(150, 24);
            this.txtId.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtId.Name = "txtId";

            // lblNombre
            this.lblNombre.Text = "NOMBRE:";
            this.lblNombre.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNombre.ForeColor = System.Drawing.Color.FromArgb(73, 80, 87);
            this.lblNombre.Location = new System.Drawing.Point(15, 60);
            this.lblNombre.Size = new System.Drawing.Size(80, 20);

            this.txtNombre.Location = new System.Drawing.Point(100, 57);
            this.txtNombre.Size = new System.Drawing.Size(350, 24);
            this.txtNombre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNombre.Name = "txtNombre";

            // lblDescripcion
            this.lblDescripcion.Text = "DESCRIPCIÓN:";
            this.lblDescripcion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDescripcion.ForeColor = System.Drawing.Color.FromArgb(73, 80, 87);
            this.lblDescripcion.Location = new System.Drawing.Point(15, 100);
            this.lblDescripcion.Size = new System.Drawing.Size(90, 20);

            this.txtDescripcion.Location = new System.Drawing.Point(110, 97);
            this.txtDescripcion.Size = new System.Drawing.Size(600, 24);
            this.txtDescripcion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDescripcion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDescripcion.Name = "txtDescripcion";

            // chkWebService
            this.chkWebService.Text = "Usar WebService";
            this.chkWebService.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkWebService.ForeColor = System.Drawing.Color.FromArgb(73, 80, 87);
            this.chkWebService.Location = new System.Drawing.Point(730, 20);
            this.chkWebService.Size = new System.Drawing.Size(140, 20);
            this.chkWebService.Name = "chkWebService";

            this.pnlFormulario.Controls.Add(this.lblId);
            this.pnlFormulario.Controls.Add(this.txtId);
            this.pnlFormulario.Controls.Add(this.lblNombre);
            this.pnlFormulario.Controls.Add(this.txtNombre);
            this.pnlFormulario.Controls.Add(this.lblDescripcion);
            this.pnlFormulario.Controls.Add(this.txtDescripcion);
            this.pnlFormulario.Controls.Add(this.chkWebService);

            // ─────────────────────────────────────────
            // PANEL BOTONES
            // ─────────────────────────────────────────
            this.pnlBotones.BackColor = System.Drawing.Color.FromArgb(233, 236, 239);
            this.pnlBotones.Location = new System.Drawing.Point(10, 250);
            this.pnlBotones.Size = new System.Drawing.Size(880, 55);

            // Botón Agregar — Verde
            this.btnAgregar.Text = "➕  Agregar";
            this.btnAgregar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAgregar.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this.btnAgregar.ForeColor = System.Drawing.Color.White;
            this.btnAgregar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregar.FlatAppearance.BorderSize = 0;
            this.btnAgregar.Location = new System.Drawing.Point(10, 10);
            this.btnAgregar.Size = new System.Drawing.Size(120, 34);
            this.btnAgregar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);

            // Botón Actualizar — Azul
            this.btnActualizar.Text = "✏  Actualizar";
            this.btnActualizar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnActualizar.BackColor = System.Drawing.Color.FromArgb(0, 123, 255);
            this.btnActualizar.ForeColor = System.Drawing.Color.White;
            this.btnActualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActualizar.FlatAppearance.BorderSize = 0;
            this.btnActualizar.Location = new System.Drawing.Point(140, 10);
            this.btnActualizar.Size = new System.Drawing.Size(120, 34);
            this.btnActualizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnActualizar.Enabled = false;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);

            // Botón Eliminar — Rojo
            this.btnEliminar.Text = "🗑  Eliminar";
            this.btnEliminar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEliminar.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnEliminar.ForeColor = System.Drawing.Color.White;
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.FlatAppearance.BorderSize = 0;
            this.btnEliminar.Location = new System.Drawing.Point(270, 10);
            this.btnEliminar.Size = new System.Drawing.Size(120, 34);
            this.btnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEliminar.Enabled = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);

            // Botón Consultar — Gris oscuro
            this.btnConsultar.Text = "🔍  Consultar";
            this.btnConsultar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnConsultar.BackColor = System.Drawing.Color.FromArgb(52, 58, 64);
            this.btnConsultar.ForeColor = System.Drawing.Color.White;
            this.btnConsultar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConsultar.FlatAppearance.BorderSize = 0;
            this.btnConsultar.Location = new System.Drawing.Point(400, 10);
            this.btnConsultar.Size = new System.Drawing.Size(120, 34);
            this.btnConsultar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConsultar.Click += new System.EventHandler(this.btnConsultar_Click);

            // Botón Limpiar — Naranja
            this.btnLimpiar.Text = "🧹  Limpiar";
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLimpiar.BackColor = System.Drawing.Color.FromArgb(253, 126, 20);
            this.btnLimpiar.ForeColor = System.Drawing.Color.White;
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.FlatAppearance.BorderSize = 0;
            this.btnLimpiar.Location = new System.Drawing.Point(530, 10);
            this.btnLimpiar.Size = new System.Drawing.Size(120, 34);
            this.btnLimpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);

            this.pnlBotones.Controls.Add(this.btnAgregar);
            this.pnlBotones.Controls.Add(this.btnActualizar);
            this.pnlBotones.Controls.Add(this.btnEliminar);
            this.pnlBotones.Controls.Add(this.btnConsultar);
            this.pnlBotones.Controls.Add(this.btnLimpiar);

            // ─────────────────────────────────────────
            // LABEL MENSAJE
            // ─────────────────────────────────────────
            this.lblMensaje.Text = "";
            this.lblMensaje.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMensaje.Location = new System.Drawing.Point(15, 315);
            this.lblMensaje.Size = new System.Drawing.Size(870, 22);
            this.lblMensaje.Name = "lblMensaje";

            // ─────────────────────────────────────────
            // PANEL GRID
            // ─────────────────────────────────────────
            this.pnlGrid.BackColor = System.Drawing.Color.White;
            this.pnlGrid.Location = new System.Drawing.Point(10, 342);
            this.pnlGrid.Size = new System.Drawing.Size(880, 280);
            this.pnlGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlGrid.Controls.Add(this.lblGridTitulo);
            this.pnlGrid.Controls.Add(this.dgvResultados);

            this.lblGridTitulo.Text = "RESULTADOS";
            this.lblGridTitulo.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblGridTitulo.ForeColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.lblGridTitulo.Location = new System.Drawing.Point(10, 8);
            this.lblGridTitulo.Size = new System.Drawing.Size(200, 16);

            // dgvResultados
            this.dgvResultados.Location = new System.Drawing.Point(5, 28);
            this.dgvResultados.Size = new System.Drawing.Size(868, 245);
            this.dgvResultados.Name = "dgvResultados";
            this.dgvResultados.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvResultados.ReadOnly = true;
            this.dgvResultados.AllowUserToAddRows = false;
            this.dgvResultados.RowHeadersVisible = false;
            this.dgvResultados.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvResultados.GridColor = System.Drawing.Color.FromArgb(222, 226, 230);
            this.dgvResultados.BackgroundColor = System.Drawing.Color.White;
            this.dgvResultados.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvResultados.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvResultados.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(33, 37, 41);
            this.dgvResultados.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvResultados.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvResultados.ColumnHeadersHeight = 35;
            this.dgvResultados.EnableHeadersVisualStyles = false;
            this.dgvResultados.RowTemplate.Height = 28;
            this.dgvResultados.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvResultados_CellClick);

            // ─────────────────────────────────────────
            // HISTORIAL
            // ─────────────────────────────────────────
            this.lblHistorial.Text = "HISTORIAL DE OPERACIONES";
            this.lblHistorial.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblHistorial.ForeColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.lblHistorial.Location = new System.Drawing.Point(15, 632);
            this.lblHistorial.Size = new System.Drawing.Size(300, 16);

            this.lstHistorial.Location = new System.Drawing.Point(10, 652);
            this.lstHistorial.Size = new System.Drawing.Size(880, 100);
            this.lstHistorial.Font = new System.Drawing.Font("Consolas", 8F);
            this.lstHistorial.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstHistorial.BackColor = System.Drawing.Color.FromArgb(33, 37, 41);
            this.lstHistorial.ForeColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this.lstHistorial.Name = "lstHistorial";

            // ─────────────────────────────────────────
            // STATUS STRIP
            // ─────────────────────────────────────────
            this.lblEstado.Text = "✔ Listo";
            this.lblEstado.ForeColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);

            this.lblSeparador.Text = " | ";
            this.lblSeparador.ForeColor = System.Drawing.Color.Gray;

            this.lblModo.Text = "Modo: Stored Procedures";
            this.lblModo.ForeColor = System.Drawing.Color.FromArgb(0, 123, 255);
            this.lblModo.Font = new System.Drawing.Font("Segoe UI", 8F);

            this.lblSeparador2.Text = " | ";
            this.lblSeparador2.ForeColor = System.Drawing.Color.Gray;

            this.lblHora.Text = "";
            this.lblHora.ForeColor = System.Drawing.Color.Gray;
            this.lblHora.Font = new System.Drawing.Font("Segoe UI", 8F);

            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[]
            {
                this.lblEstado,
                this.lblSeparador,
                this.lblModo,
                this.lblSeparador2,
                this.lblHora
            });
            this.statusStrip.BackColor = System.Drawing.Color.FromArgb(233, 236, 239);

            // ─────────────────────────────────────────
            // EVENTOS
            // ─────────────────────────────────────────
            this.txtId.TextChanged += new System.EventHandler(this.txtId_TextChanged);
            this.chkWebService.CheckedChanged += new System.EventHandler(this.chkWebService_CheckedChanged);
            this.Load += new System.EventHandler(this.Form1_Load);

            // ─────────────────────────────────────────
            // FORM
            // ─────────────────────────────────────────
            this.ClientSize = new System.Drawing.Size(900, 790);
            this.Text = "Examen Bansi — Mantenimiento de Catálogo";
            this.BackColor = System.Drawing.Color.FromArgb(241, 243, 245);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(920, 840);

            this.Controls.Add(this.pnlTitulo);
            this.Controls.Add(this.pnlFormulario);
            this.Controls.Add(this.pnlBotones);
            this.Controls.Add(this.lblMensaje);
            this.Controls.Add(this.pnlGrid);
            this.Controls.Add(this.lblHistorial);
            this.Controls.Add(this.lstHistorial);
            this.Controls.Add(this.statusStrip);

            ((System.ComponentModel.ISupportInitialize)(this.dgvResultados)).EndInit();
            this.pnlTitulo.ResumeLayout(false);
            this.pnlFormulario.ResumeLayout(false);
            this.pnlFormulario.PerformLayout();
            this.pnlBotones.ResumeLayout(false);
            this.pnlGrid.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnConsultar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.DataGridView dgvResultados;
        private System.Windows.Forms.Label lblMensaje;
        private System.Windows.Forms.CheckBox chkWebService;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.Panel pnlTitulo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Panel pnlFormulario;
        private System.Windows.Forms.Panel pnlBotones;
        private System.Windows.Forms.Panel pnlGrid;
        private System.Windows.Forms.Label lblGridTitulo;
        private System.Windows.Forms.ListBox lstHistorial;
        private System.Windows.Forms.Label lblHistorial;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblEstado;
        private System.Windows.Forms.ToolStripStatusLabel lblSeparador;
        private System.Windows.Forms.ToolStripStatusLabel lblModo;
        private System.Windows.Forms.ToolStripStatusLabel lblSeparador2;
        private System.Windows.Forms.ToolStripStatusLabel lblHora;

        #endregion
    }
}