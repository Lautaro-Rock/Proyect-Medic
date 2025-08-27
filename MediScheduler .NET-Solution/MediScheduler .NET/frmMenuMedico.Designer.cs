namespace MediScheduler.NET
{
    partial class frmMenuMedico
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.turnosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.nuevoTurnoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.modificarTurnosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listarTurnosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cancelarTurnoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.medicosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.agregarMedicoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.eliminarMedicoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editarMedicoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listarMedicosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.registrarPacienteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.registrarNuevoPacienteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.eliminarPacienteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editarPacienteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listarPacientesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.especialidadesMedicasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.nuevaEspecialidadToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editarEspecialidadToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.eliminarEspecialidadToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listarEspecialidadToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reportesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.informeDelMesActualToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reporteDelMesActualToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reporteDelAñoActualToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.seleccionarFechaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.diagnosticoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.generarDiagnosticoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editarDiagnosticoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.liToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.buttonFuction = new System.Windows.Forms.ToolStripMenuItem();
            this.habilitarBotonesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ocultarBotonesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.modoOscuroToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.restablecerModoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dgvDatos = new System.Windows.Forms.DataGridView();
            this.TextMedic = new System.Windows.Forms.Label();
            this.DeleteButton = new System.Windows.Forms.Button();
            this.InabilitarPacienteButton = new System.Windows.Forms.Button();
            this.InabilirarButtoneEspecialidad = new System.Windows.Forms.Button();
            this.CerrarTurnoDelete = new System.Windows.Forms.Button();
            this.exportarReporteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.SpringGreen;
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Visible;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.turnosToolStripMenuItem,
            this.medicosToolStripMenuItem,
            this.registrarPacienteToolStripMenuItem,
            this.especialidadesMedicasToolStripMenuItem,
            this.reportesToolStripMenuItem,
            this.diagnosticoToolStripMenuItem,
            this.buttonFuction});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(10);
            this.menuStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
            this.menuStrip1.Size = new System.Drawing.Size(972, 42);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // turnosToolStripMenuItem
            // 
            this.turnosToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.nuevoTurnoToolStripMenuItem,
            this.modificarTurnosToolStripMenuItem,
            this.listarTurnosToolStripMenuItem,
            this.cancelarTurnoToolStripMenuItem});
            this.turnosToolStripMenuItem.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F);
            this.turnosToolStripMenuItem.Name = "turnosToolStripMenuItem";
            this.turnosToolStripMenuItem.Size = new System.Drawing.Size(76, 22);
            this.turnosToolStripMenuItem.Text = "Turnos";
            // 
            // nuevoTurnoToolStripMenuItem
            // 
            this.nuevoTurnoToolStripMenuItem.Name = "nuevoTurnoToolStripMenuItem";
            this.nuevoTurnoToolStripMenuItem.Size = new System.Drawing.Size(209, 22);
            this.nuevoTurnoToolStripMenuItem.Text = "Nuevo Turno";
            this.nuevoTurnoToolStripMenuItem.Click += new System.EventHandler(this.nuevoTurnoToolStripMenuItem_Click);
            // 
            // modificarTurnosToolStripMenuItem
            // 
            this.modificarTurnosToolStripMenuItem.Name = "modificarTurnosToolStripMenuItem";
            this.modificarTurnosToolStripMenuItem.Size = new System.Drawing.Size(209, 22);
            this.modificarTurnosToolStripMenuItem.Text = "Modificar Turnos";
            this.modificarTurnosToolStripMenuItem.Click += new System.EventHandler(this.modificarTurnosToolStripMenuItem_Click);
            // 
            // listarTurnosToolStripMenuItem
            // 
            this.listarTurnosToolStripMenuItem.Name = "listarTurnosToolStripMenuItem";
            this.listarTurnosToolStripMenuItem.Size = new System.Drawing.Size(209, 22);
            this.listarTurnosToolStripMenuItem.Text = "Listar Turnos";
            this.listarTurnosToolStripMenuItem.Click += new System.EventHandler(this.listarTurnosToolStripMenuItem_Click);
            // 
            // cancelarTurnoToolStripMenuItem
            // 
            this.cancelarTurnoToolStripMenuItem.Name = "cancelarTurnoToolStripMenuItem";
            this.cancelarTurnoToolStripMenuItem.Size = new System.Drawing.Size(209, 22);
            this.cancelarTurnoToolStripMenuItem.Text = "CerrarTurno";
            this.cancelarTurnoToolStripMenuItem.Click += new System.EventHandler(this.cancelarTurnoToolStripMenuItem_Click);
            // 
            // medicosToolStripMenuItem
            // 
            this.medicosToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.agregarMedicoToolStripMenuItem,
            this.eliminarMedicoToolStripMenuItem,
            this.editarMedicoToolStripMenuItem,
            this.listarMedicosToolStripMenuItem});
            this.medicosToolStripMenuItem.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F);
            this.medicosToolStripMenuItem.Name = "medicosToolStripMenuItem";
            this.medicosToolStripMenuItem.Size = new System.Drawing.Size(86, 22);
            this.medicosToolStripMenuItem.Text = "Medicos";
            this.medicosToolStripMenuItem.Click += new System.EventHandler(this.medicosToolStripMenuItem_Click);
            // 
            // agregarMedicoToolStripMenuItem
            // 
            this.agregarMedicoToolStripMenuItem.Name = "agregarMedicoToolStripMenuItem";
            this.agregarMedicoToolStripMenuItem.Size = new System.Drawing.Size(203, 22);
            this.agregarMedicoToolStripMenuItem.Text = "Agregar Medico";
            this.agregarMedicoToolStripMenuItem.Click += new System.EventHandler(this.agregarMedicoToolStripMenuItem_Click);
            // 
            // eliminarMedicoToolStripMenuItem
            // 
            this.eliminarMedicoToolStripMenuItem.Name = "eliminarMedicoToolStripMenuItem";
            this.eliminarMedicoToolStripMenuItem.Size = new System.Drawing.Size(203, 22);
            this.eliminarMedicoToolStripMenuItem.Text = "Eliminar Medico";
            this.eliminarMedicoToolStripMenuItem.Click += new System.EventHandler(this.eliminarMedicoToolStripMenuItem_Click);
            // 
            // editarMedicoToolStripMenuItem
            // 
            this.editarMedicoToolStripMenuItem.Name = "editarMedicoToolStripMenuItem";
            this.editarMedicoToolStripMenuItem.Size = new System.Drawing.Size(203, 22);
            this.editarMedicoToolStripMenuItem.Text = "Editar Medico";
            this.editarMedicoToolStripMenuItem.Click += new System.EventHandler(this.editarMedicoToolStripMenuItem_Click);
            // 
            // listarMedicosToolStripMenuItem
            // 
            this.listarMedicosToolStripMenuItem.Name = "listarMedicosToolStripMenuItem";
            this.listarMedicosToolStripMenuItem.Size = new System.Drawing.Size(203, 22);
            this.listarMedicosToolStripMenuItem.Text = "Listar Medicos";
            this.listarMedicosToolStripMenuItem.Click += new System.EventHandler(this.listarMedicosToolStripMenuItem_Click_1);
            // 
            // registrarPacienteToolStripMenuItem
            // 
            this.registrarPacienteToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.registrarNuevoPacienteToolStripMenuItem,
            this.eliminarPacienteToolStripMenuItem,
            this.editarPacienteToolStripMenuItem,
            this.listarPacientesToolStripMenuItem});
            this.registrarPacienteToolStripMenuItem.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F);
            this.registrarPacienteToolStripMenuItem.Name = "registrarPacienteToolStripMenuItem";
            this.registrarPacienteToolStripMenuItem.Size = new System.Drawing.Size(91, 22);
            this.registrarPacienteToolStripMenuItem.Text = "Paciente";
            this.registrarPacienteToolStripMenuItem.Click += new System.EventHandler(this.registrarPacienteToolStripMenuItem_Click);
            // 
            // registrarNuevoPacienteToolStripMenuItem
            // 
            this.registrarNuevoPacienteToolStripMenuItem.Name = "registrarNuevoPacienteToolStripMenuItem";
            this.registrarNuevoPacienteToolStripMenuItem.Size = new System.Drawing.Size(221, 22);
            this.registrarNuevoPacienteToolStripMenuItem.Text = "Nuevo Paciente";
            this.registrarNuevoPacienteToolStripMenuItem.Click += new System.EventHandler(this.registrarNuevoPacienteToolStripMenuItem_Click);
            // 
            // eliminarPacienteToolStripMenuItem
            // 
            this.eliminarPacienteToolStripMenuItem.Name = "eliminarPacienteToolStripMenuItem";
            this.eliminarPacienteToolStripMenuItem.Size = new System.Drawing.Size(221, 22);
            this.eliminarPacienteToolStripMenuItem.Text = "Inabilitar Paciente";
            this.eliminarPacienteToolStripMenuItem.Click += new System.EventHandler(this.eliminarPacienteToolStripMenuItem_Click);
            // 
            // editarPacienteToolStripMenuItem
            // 
            this.editarPacienteToolStripMenuItem.Name = "editarPacienteToolStripMenuItem";
            this.editarPacienteToolStripMenuItem.Size = new System.Drawing.Size(221, 22);
            this.editarPacienteToolStripMenuItem.Text = "Editar Paciente";
            this.editarPacienteToolStripMenuItem.Click += new System.EventHandler(this.editarPacienteToolStripMenuItem_Click);
            // 
            // listarPacientesToolStripMenuItem
            // 
            this.listarPacientesToolStripMenuItem.Name = "listarPacientesToolStripMenuItem";
            this.listarPacientesToolStripMenuItem.Size = new System.Drawing.Size(221, 22);
            this.listarPacientesToolStripMenuItem.Text = "Listar Pacientes";
            this.listarPacientesToolStripMenuItem.Click += new System.EventHandler(this.listarPacientesToolStripMenuItem_Click_1);
            // 
            // especialidadesMedicasToolStripMenuItem
            // 
            this.especialidadesMedicasToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.nuevaEspecialidadToolStripMenuItem,
            this.editarEspecialidadToolStripMenuItem,
            this.eliminarEspecialidadToolStripMenuItem,
            this.listarEspecialidadToolStripMenuItem});
            this.especialidadesMedicasToolStripMenuItem.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.especialidadesMedicasToolStripMenuItem.Name = "especialidadesMedicasToolStripMenuItem";
            this.especialidadesMedicasToolStripMenuItem.Size = new System.Drawing.Size(211, 22);
            this.especialidadesMedicasToolStripMenuItem.Text = "Especialidades Medicas";
            this.especialidadesMedicasToolStripMenuItem.Click += new System.EventHandler(this.especialidadesMedicasToolStripMenuItem_Click);
            // 
            // nuevaEspecialidadToolStripMenuItem
            // 
            this.nuevaEspecialidadToolStripMenuItem.Name = "nuevaEspecialidadToolStripMenuItem";
            this.nuevaEspecialidadToolStripMenuItem.Size = new System.Drawing.Size(251, 22);
            this.nuevaEspecialidadToolStripMenuItem.Text = "Nueva especialidad";
            this.nuevaEspecialidadToolStripMenuItem.Click += new System.EventHandler(this.nuevaEspecialidadToolStripMenuItem_Click);
            // 
            // editarEspecialidadToolStripMenuItem
            // 
            this.editarEspecialidadToolStripMenuItem.Name = "editarEspecialidadToolStripMenuItem";
            this.editarEspecialidadToolStripMenuItem.Size = new System.Drawing.Size(251, 22);
            this.editarEspecialidadToolStripMenuItem.Text = "Editar especialidad";
            this.editarEspecialidadToolStripMenuItem.Click += new System.EventHandler(this.editarEspecialidadToolStripMenuItem_Click);
            // 
            // eliminarEspecialidadToolStripMenuItem
            // 
            this.eliminarEspecialidadToolStripMenuItem.Name = "eliminarEspecialidadToolStripMenuItem";
            this.eliminarEspecialidadToolStripMenuItem.Size = new System.Drawing.Size(251, 22);
            this.eliminarEspecialidadToolStripMenuItem.Text = "Inabilitar especialidad";
            this.eliminarEspecialidadToolStripMenuItem.Click += new System.EventHandler(this.eliminarEspecialidadToolStripMenuItem_Click);
            // 
            // listarEspecialidadToolStripMenuItem
            // 
            this.listarEspecialidadToolStripMenuItem.Name = "listarEspecialidadToolStripMenuItem";
            this.listarEspecialidadToolStripMenuItem.Size = new System.Drawing.Size(251, 22);
            this.listarEspecialidadToolStripMenuItem.Text = "Listar especialidad";
            this.listarEspecialidadToolStripMenuItem.Click += new System.EventHandler(this.listarEspecialidadToolStripMenuItem_Click);
            // 
            // reportesToolStripMenuItem
            // 
            this.reportesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.informeDelMesActualToolStripMenuItem,
            this.reporteDelMesActualToolStripMenuItem,
            this.reporteDelAñoActualToolStripMenuItem,
            this.seleccionarFechaToolStripMenuItem,
            this.exportarReporteToolStripMenuItem});
            this.reportesToolStripMenuItem.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F);
            this.reportesToolStripMenuItem.Name = "reportesToolStripMenuItem";
            this.reportesToolStripMenuItem.Size = new System.Drawing.Size(98, 22);
            this.reportesToolStripMenuItem.Text = "Reportes ";
            // 
            // informeDelMesActualToolStripMenuItem
            // 
            this.informeDelMesActualToolStripMenuItem.Name = "informeDelMesActualToolStripMenuItem";
            this.informeDelMesActualToolStripMenuItem.Size = new System.Drawing.Size(304, 22);
            this.informeDelMesActualToolStripMenuItem.Text = "Reporte de la semana actual";
            this.informeDelMesActualToolStripMenuItem.Click += new System.EventHandler(this.informeDelMesActualToolStripMenuItem_Click);
            // 
            // reporteDelMesActualToolStripMenuItem
            // 
            this.reporteDelMesActualToolStripMenuItem.Name = "reporteDelMesActualToolStripMenuItem";
            this.reporteDelMesActualToolStripMenuItem.Size = new System.Drawing.Size(304, 22);
            this.reporteDelMesActualToolStripMenuItem.Text = "Reporte del mes actual";
            this.reporteDelMesActualToolStripMenuItem.Click += new System.EventHandler(this.reporteDelMesActualToolStripMenuItem_Click);
            // 
            // reporteDelAñoActualToolStripMenuItem
            // 
            this.reporteDelAñoActualToolStripMenuItem.Name = "reporteDelAñoActualToolStripMenuItem";
            this.reporteDelAñoActualToolStripMenuItem.Size = new System.Drawing.Size(304, 22);
            this.reporteDelAñoActualToolStripMenuItem.Text = "Reporte del año actual";
            this.reporteDelAñoActualToolStripMenuItem.Click += new System.EventHandler(this.reporteDelAñoActualToolStripMenuItem_Click);
            // 
            // seleccionarFechaToolStripMenuItem
            // 
            this.seleccionarFechaToolStripMenuItem.Name = "seleccionarFechaToolStripMenuItem";
            this.seleccionarFechaToolStripMenuItem.Size = new System.Drawing.Size(304, 22);
            this.seleccionarFechaToolStripMenuItem.Text = "Seleccionar fecha ";
            this.seleccionarFechaToolStripMenuItem.Click += new System.EventHandler(this.seleccionarFechaToolStripMenuItem_Click);
            // 
            // diagnosticoToolStripMenuItem
            // 
            this.diagnosticoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.generarDiagnosticoToolStripMenuItem,
            this.editarDiagnosticoToolStripMenuItem,
            this.liToolStripMenuItem});
            this.diagnosticoToolStripMenuItem.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F);
            this.diagnosticoToolStripMenuItem.Name = "diagnosticoToolStripMenuItem";
            this.diagnosticoToolStripMenuItem.Size = new System.Drawing.Size(115, 22);
            this.diagnosticoToolStripMenuItem.Text = "Diagnostico";
            // 
            // generarDiagnosticoToolStripMenuItem
            // 
            this.generarDiagnosticoToolStripMenuItem.Name = "generarDiagnosticoToolStripMenuItem";
            this.generarDiagnosticoToolStripMenuItem.Size = new System.Drawing.Size(242, 22);
            this.generarDiagnosticoToolStripMenuItem.Text = "Generar Diagnostico";
            this.generarDiagnosticoToolStripMenuItem.Click += new System.EventHandler(this.generarDiagnosticoToolStripMenuItem_Click);
            // 
            // editarDiagnosticoToolStripMenuItem
            // 
            this.editarDiagnosticoToolStripMenuItem.Name = "editarDiagnosticoToolStripMenuItem";
            this.editarDiagnosticoToolStripMenuItem.Size = new System.Drawing.Size(242, 22);
            this.editarDiagnosticoToolStripMenuItem.Text = "Editar Diagnostico";
            this.editarDiagnosticoToolStripMenuItem.Click += new System.EventHandler(this.editarDiagnosticoToolStripMenuItem_Click);
            // 
            // liToolStripMenuItem
            // 
            this.liToolStripMenuItem.Name = "liToolStripMenuItem";
            this.liToolStripMenuItem.Size = new System.Drawing.Size(242, 22);
            this.liToolStripMenuItem.Text = "Listar Diagnosticos";
            this.liToolStripMenuItem.Click += new System.EventHandler(this.liToolStripMenuItem_Click);
            // 
            // buttonFuction
            // 
            this.buttonFuction.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.habilitarBotonesToolStripMenuItem,
            this.ocultarBotonesToolStripMenuItem,
            this.modoOscuroToolStripMenuItem,
            this.restablecerModoToolStripMenuItem});
            this.buttonFuction.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F);
            this.buttonFuction.Name = "buttonFuction";
            this.buttonFuction.Size = new System.Drawing.Size(132, 22);
            this.buttonFuction.Text = "Configuracion";
            this.buttonFuction.Click += new System.EventHandler(this.buttonFuction_Click);
            // 
            // habilitarBotonesToolStripMenuItem
            // 
            this.habilitarBotonesToolStripMenuItem.Name = "habilitarBotonesToolStripMenuItem";
            this.habilitarBotonesToolStripMenuItem.Size = new System.Drawing.Size(221, 22);
            this.habilitarBotonesToolStripMenuItem.Text = "Habilitar botones";
            this.habilitarBotonesToolStripMenuItem.Click += new System.EventHandler(this.habilitarBotonesToolStripMenuItem_Click);
            // 
            // ocultarBotonesToolStripMenuItem
            // 
            this.ocultarBotonesToolStripMenuItem.Name = "ocultarBotonesToolStripMenuItem";
            this.ocultarBotonesToolStripMenuItem.Size = new System.Drawing.Size(221, 22);
            this.ocultarBotonesToolStripMenuItem.Text = "Ocultar botones";
            this.ocultarBotonesToolStripMenuItem.Click += new System.EventHandler(this.ocultarBotonesToolStripMenuItem_Click);
            // 
            // modoOscuroToolStripMenuItem
            // 
            this.modoOscuroToolStripMenuItem.Name = "modoOscuroToolStripMenuItem";
            this.modoOscuroToolStripMenuItem.Size = new System.Drawing.Size(221, 22);
            this.modoOscuroToolStripMenuItem.Text = "Modo oscuro";
            this.modoOscuroToolStripMenuItem.Click += new System.EventHandler(this.modoOscuroToolStripMenuItem_Click);
            // 
            // restablecerModoToolStripMenuItem
            // 
            this.restablecerModoToolStripMenuItem.Name = "restablecerModoToolStripMenuItem";
            this.restablecerModoToolStripMenuItem.Size = new System.Drawing.Size(221, 22);
            this.restablecerModoToolStripMenuItem.Text = "Restablecer Modo";
            this.restablecerModoToolStripMenuItem.Click += new System.EventHandler(this.restablecerModoToolStripMenuItem_Click);
            // 
            // dgvDatos
            // 
            this.dgvDatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDatos.Location = new System.Drawing.Point(37, 78);
            this.dgvDatos.Name = "dgvDatos";
            this.dgvDatos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDatos.Size = new System.Drawing.Size(889, 294);
            this.dgvDatos.TabIndex = 1;
            this.dgvDatos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.dgvDatos.SelectionChanged += new System.EventHandler(this.dgvDatos_SelectionChanged);
            // 
            // TextMedic
            // 
            this.TextMedic.AutoSize = true;
            this.TextMedic.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextMedic.ForeColor = System.Drawing.Color.Red;
            this.TextMedic.Location = new System.Drawing.Point(232, 60);
            this.TextMedic.Name = "TextMedic";
            this.TextMedic.Size = new System.Drawing.Size(0, 15);
            this.TextMedic.TabIndex = 4;
            this.TextMedic.Visible = false;
            // 
            // DeleteButton
            // 
            this.DeleteButton.BackColor = System.Drawing.Color.SpringGreen;
            this.DeleteButton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.DeleteButton.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DeleteButton.Location = new System.Drawing.Point(12, 396);
            this.DeleteButton.Name = "DeleteButton";
            this.DeleteButton.Size = new System.Drawing.Size(191, 33);
            this.DeleteButton.TabIndex = 5;
            this.DeleteButton.Text = "Eliminar medico";
            this.DeleteButton.UseVisualStyleBackColor = false;
            this.DeleteButton.Visible = false;
            this.DeleteButton.Click += new System.EventHandler(this.DeleteButton_Click);
            // 
            // InabilitarPacienteButton
            // 
            this.InabilitarPacienteButton.BackColor = System.Drawing.Color.SpringGreen;
            this.InabilitarPacienteButton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.InabilitarPacienteButton.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F);
            this.InabilitarPacienteButton.Location = new System.Drawing.Point(262, 396);
            this.InabilitarPacienteButton.Name = "InabilitarPacienteButton";
            this.InabilitarPacienteButton.Size = new System.Drawing.Size(191, 33);
            this.InabilitarPacienteButton.TabIndex = 6;
            this.InabilitarPacienteButton.Text = "Inabilitar paciente";
            this.InabilitarPacienteButton.UseVisualStyleBackColor = false;
            this.InabilitarPacienteButton.Visible = false;
            this.InabilitarPacienteButton.Click += new System.EventHandler(this.InabilitarPaciente_Click);
            // 
            // InabilirarButtoneEspecialidad
            // 
            this.InabilirarButtoneEspecialidad.BackColor = System.Drawing.Color.SpringGreen;
            this.InabilirarButtoneEspecialidad.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.InabilirarButtoneEspecialidad.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F);
            this.InabilirarButtoneEspecialidad.Location = new System.Drawing.Point(516, 396);
            this.InabilirarButtoneEspecialidad.Name = "InabilirarButtoneEspecialidad";
            this.InabilirarButtoneEspecialidad.Size = new System.Drawing.Size(191, 33);
            this.InabilirarButtoneEspecialidad.TabIndex = 7;
            this.InabilirarButtoneEspecialidad.Text = "Inabilitar especialidad";
            this.InabilirarButtoneEspecialidad.UseVisualStyleBackColor = false;
            this.InabilirarButtoneEspecialidad.Visible = false;
            this.InabilirarButtoneEspecialidad.Click += new System.EventHandler(this.button1_Click);
            // 
            // CerrarTurnoDelete
            // 
            this.CerrarTurnoDelete.BackColor = System.Drawing.Color.SpringGreen;
            this.CerrarTurnoDelete.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.CerrarTurnoDelete.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F);
            this.CerrarTurnoDelete.Location = new System.Drawing.Point(755, 396);
            this.CerrarTurnoDelete.Name = "CerrarTurnoDelete";
            this.CerrarTurnoDelete.Size = new System.Drawing.Size(191, 33);
            this.CerrarTurnoDelete.TabIndex = 8;
            this.CerrarTurnoDelete.Text = "Cerrar turno";
            this.CerrarTurnoDelete.UseVisualStyleBackColor = false;
            this.CerrarTurnoDelete.Visible = false;
            this.CerrarTurnoDelete.Click += new System.EventHandler(this.CerrarTurnoDelete_Click);
            // 
            // exportarReporteToolStripMenuItem
            // 
            this.exportarReporteToolStripMenuItem.Name = "exportarReporteToolStripMenuItem";
            this.exportarReporteToolStripMenuItem.Size = new System.Drawing.Size(304, 22);
            this.exportarReporteToolStripMenuItem.Text = "Exportar Reporte";
            this.exportarReporteToolStripMenuItem.Click += new System.EventHandler(this.exportarReporteToolStripMenuItem_Click);
            // 
            // frmMenuMedico
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(972, 449);
            this.Controls.Add(this.CerrarTurnoDelete);
            this.Controls.Add(this.InabilirarButtoneEspecialidad);
            this.Controls.Add(this.InabilitarPacienteButton);
            this.Controls.Add(this.DeleteButton);
            this.Controls.Add(this.TextMedic);
            this.Controls.Add(this.dgvDatos);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmMenuMedico";
            this.Text = "MenuMedico";
            this.Load += new System.EventHandler(this.frmMenuMedico_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem turnosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem nuevoTurnoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem modificarTurnosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listarTurnosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem medicosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cancelarTurnoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem agregarMedicoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem eliminarMedicoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editarMedicoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem registrarPacienteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem registrarNuevoPacienteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem eliminarPacienteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editarPacienteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem especialidadesMedicasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reportesToolStripMenuItem;
        private System.Windows.Forms.DataGridView dgvDatos;
        private System.Windows.Forms.ToolStripMenuItem nuevaEspecialidadToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editarEspecialidadToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem eliminarEspecialidadToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listarEspecialidadToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listarMedicosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listarPacientesToolStripMenuItem;
        private System.Windows.Forms.Label TextMedic;
        private System.Windows.Forms.Button DeleteButton;
        private System.Windows.Forms.Button InabilitarPacienteButton;
        private System.Windows.Forms.Button InabilirarButtoneEspecialidad;
        private System.Windows.Forms.Button CerrarTurnoDelete;
        private System.Windows.Forms.ToolStripMenuItem buttonFuction;
        private System.Windows.Forms.ToolStripMenuItem habilitarBotonesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ocultarBotonesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem informeDelMesActualToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reporteDelMesActualToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reporteDelAñoActualToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem diagnosticoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem generarDiagnosticoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem seleccionarFechaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editarDiagnosticoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem liToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem modoOscuroToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem restablecerModoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exportarReporteToolStripMenuItem;
    }
}