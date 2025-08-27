using ClosedXML.Excel;
using Dominio;
using Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MediScheduler.NET
{
    public partial class frmMenuMedico : Form
    {
        private int idMedicoSeleccionado = -1;
        private int idPacienteSeleccionado = -1;
        private int idEspecialidadSeleccionada = -1;
        private int idTurnoSeleccionado = -1;
        private DateTime fechaSeleccionada;

        public frmMenuMedico()
        {
            InitializeComponent();
        }

        private void medicosToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void registrarPacienteToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void registrarNuevoPacienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNewPaciente frmNewPaciente = new frmNewPaciente();
            frmNewPaciente.ShowDialog();
        }

        private void especialidadesMedicasToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void agregarMedicoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNewMedico frmNewMedico = new frmNewMedico();
            frmNewMedico.ShowDialog();
        }

        private void nuevaEspecialidadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNewEspecialidad nuevaEspecialidad = new frmNewEspecialidad();
            nuevaEspecialidad.ShowDialog();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
    
        }

        private void listarEspecialidadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                NegocioEspecialidad negocioEspecialidad = new NegocioEspecialidad();
                List<Especialidad> especialidades = negocioEspecialidad.ListarEspecialidad();
                dgvDatos.DataSource = null;
                dgvDatos.DataSource = especialidades;
                dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar las especialidades: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw ex;
            }
        }

        private void listarPacientesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void listarTurnosToolStripMenuItem_Click(object sender, EventArgs e)
        {

            try
            {
                NegocioTurno negocioTurno = new NegocioTurno();
                List<Turno> turnos = negocioTurno.ListarTurnos();
                dgvDatos.DataSource = null;
                dgvDatos.DataSource = turnos;
                dgvDatos.Columns["IdPaciente"].Visible = false;
                dgvDatos.Columns["IdMedico"].Visible = false;
                dgvDatos.Columns["Identificador"].DisplayIndex = 0;
                dgvDatos.Columns["Paciente"].DisplayIndex = 1;
                dgvDatos.Columns["Medico"].DisplayIndex = 2;
                dgvDatos.Columns["Especialidad"].DisplayIndex = 3;
                dgvDatos.Columns["Fecha"].DisplayIndex = 4;
                dgvDatos.Columns["Estado"].DisplayIndex = 5;
                dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los turnos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw ex;
            }
        }

        private void listarMedicosToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            try
            {
                NegocioMedico ngMedico = new NegocioMedico();
                List<Medico> medicos = ngMedico.ListarMedicos();
                dgvDatos.DataSource = null;
                dgvDatos.DataSource = medicos;
                dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los médicos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw ex;
            }
        }

        private void listarPacientesToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            try
            {
                NegocioPaciente ngPaciente = new NegocioPaciente();
                List<Paciente> pacientes = ngPaciente.ListarPacientes();
                dgvDatos.DataSource = null;
                dgvDatos.DataSource = pacientes;
                dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los pacientes: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw ex;
            }
        }

        private void cancelarTurnoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NegocioTurno negocioTurno = new NegocioTurno();
            List<Turno> turnos = negocioTurno.ListarTurnos();
            dgvDatos.DataSource = null;
            dgvDatos.DataSource = turnos;
            dgvDatos.Columns["IdPaciente"].Visible = false;
            dgvDatos.Columns["IdMedico"].Visible = false;
            dgvDatos.Columns["Identificador"].DisplayIndex = 0;
            dgvDatos.Columns["Paciente"].DisplayIndex = 1;
            dgvDatos.Columns["Medico"].DisplayIndex = 2;
            dgvDatos.Columns["Especialidad"].DisplayIndex = 3;
            dgvDatos.Columns["Fecha"].DisplayIndex = 4;
            dgvDatos.Columns["Estado"].DisplayIndex = 5;
            dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            CerrarTurnoDelete.Visible = true;
        }

        private void eliminarMedicoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                NegocioMedico ngMedico = new NegocioMedico();
                List<Medico> medicos = ngMedico.ListarMedicos();
                dgvDatos.DataSource = null;
                dgvDatos.DataSource = medicos;
                dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                DeleteButton.Visible = true;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los médicos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw ex;
            }
        }


        private void DeleteButton_Click(object sender, EventArgs e)
        {
            NegocioMedico negocioMedico = new NegocioMedico();
            try
            {
                negocioMedico.EliminarMedico(idMedicoSeleccionado);
                MessageBox.Show("Médico eliminado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DeleteButton.Visible = false;
                List<Medico> medicos = negocioMedico.ListarMedicos();
                dgvDatos.DataSource = null;
                dgvDatos.DataSource = medicos;
                dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                idMedicoSeleccionado = -1;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar el médico: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw ex;
            }
        }

        private void eliminarPacienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NegocioPaciente ngPaciente = new NegocioPaciente();
            List<Paciente> pacientes = ngPaciente.ListarPacientes();
            dgvDatos.DataSource = null;
            dgvDatos.DataSource = pacientes;
            dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            InabilitarPacienteButton.Visible=true;
        }



        private void eliminarEspecialidadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NegocioEspecialidad negocioEspecialidad = new NegocioEspecialidad();
            List<Especialidad> especialidades = negocioEspecialidad.ListarEspecialidad();
            dgvDatos.DataSource = null;
            dgvDatos.DataSource = especialidades;
            dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            InabilirarButtoneEspecialidad.Visible = true;
        }

    

        private void InabilitarPaciente_Click(object sender, EventArgs e)
        {
            NegocioPaciente negocioPaciente = new NegocioPaciente();
            try
            {
                negocioPaciente.InabilitarPaciente(idPacienteSeleccionado);
                MessageBox.Show("Paciente inabilitado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                InabilitarPacienteButton.Visible = false;
                List<Paciente> pacientes = negocioPaciente.ListarPacientes();
                dgvDatos.DataSource = null;
                dgvDatos.DataSource = pacientes;
                dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al inabilitar el paciente: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw ex;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            NegocioEspecialidad negocioEspecialidad = new NegocioEspecialidad();
            try
            {
                negocioEspecialidad.EliminarEspecialidad(idEspecialidadSeleccionada); 
                MessageBox.Show("Especialidad inabilitada correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                InabilirarButtoneEspecialidad.Visible = false;
                List<Especialidad> especialidades = negocioEspecialidad.ListarEspecialidad();
                dgvDatos.DataSource = null;
                dgvDatos.DataSource = especialidades;
                dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al inabilitar la especialidad: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw ex;
            }
        }

        private void CerrarTurnoDelete_Click(object sender, EventArgs e)
        {
            Turno turno = new Turno();
            NegocioTurno negocioTurno = new NegocioTurno();
            try
            {
                negocioTurno.CerrarTurno(idTurnoSeleccionado);
                MessageBox.Show("Turno cancelado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CerrarTurnoDelete.Visible = false;
                List<Turno> turnos = negocioTurno.ListarTurnos();
                dgvDatos.DataSource = null;
                dgvDatos.DataSource = turnos;
                dgvDatos.Columns["IdPaciente"].Visible = false;
                dgvDatos.Columns["IdMedico"].Visible = false;
                dgvDatos.Columns["Identificador"].DisplayIndex = 0;
                dgvDatos.Columns["Paciente"].DisplayIndex = 1;
                dgvDatos.Columns["Medico"].DisplayIndex = 2;
                dgvDatos.Columns["Especialidad"].DisplayIndex = 3;
                dgvDatos.Columns["Fecha"].DisplayIndex = 4;
                dgvDatos.Columns["Estado"].DisplayIndex = 5;
                dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                idTurnoSeleccionado = -1;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cancelar el turno: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw ex;
            }
        }

        private void dgvDatos_SelectionChanged(object sender, EventArgs e)
        {
            SeleccionarMedico();
            SeleccionarPaciente();
            SeleccionarEspecialidad();
            SeleccionarTurno();
        }

        private void SeleccionarPaciente()
        {
            if (dgvDatos.CurrentRow != null)
            {
                if (dgvDatos.CurrentRow.DataBoundItem is Paciente paciente)
                {
                    idPacienteSeleccionado = paciente.Id;

                }
            }
            else
            {
                MessageBox.Show("No hay fila seleccionada.");
                idPacienteSeleccionado = -1;
            }
        }

        private void SeleccionarEspecialidad()
        {
            if (dgvDatos.CurrentRow != null)
            {
                if (dgvDatos.CurrentRow.DataBoundItem is Especialidad Especialidad)
                {
                    idEspecialidadSeleccionada = Especialidad.IdEspecialidad;
                }
            }
            else
            {
                MessageBox.Show("No hay fila seleccionada.");
                idEspecialidadSeleccionada = -1;
            }
        }

        private void SeleccionarMedico()
        {
            if (dgvDatos.CurrentRow != null)
            {
                if (dgvDatos.CurrentRow.DataBoundItem is Medico medico)
                {
                    idMedicoSeleccionado = medico.Id;
                }
            }
            else
            {
                MessageBox.Show("No hay fila seleccionada.");
                idMedicoSeleccionado = -1;

            }
        }

        private void SeleccionarTurno()
        {
            if (dgvDatos.CurrentRow != null)
            {
                if(dgvDatos.CurrentRow.DataBoundItem is Turno Turno)
                {
                    idTurnoSeleccionado = Turno.Identificador;
                }
            }
            else
            {
                MessageBox.Show("No hay fila seleccionada.");
                idTurnoSeleccionado = -1;
            }
        }

        private void nuevoTurnoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNewTurno frmNewTurno = new frmNewTurno();
            frmNewTurno.ShowDialog();
        }

        private void editarMedicoToolStripMenuItem_Click(object sender, EventArgs e)
        {
         frmEditMedico frmEditMedico = new frmEditMedico();
            frmEditMedico.ShowDialog(); 
        }

        private void editarPacienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEditPaciente frmEditPaciente = new frmEditPaciente();    
            frmEditPaciente.ShowDialog();
        }

        private void editarEspecialidadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEditEspecialidad frmEditEspecialidad = new frmEditEspecialidad();
            frmEditEspecialidad.ShowDialog();
        }

        private void buttonFuction_Click(object sender, EventArgs e)
        {
      
        }

        private void habilitarBotonesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DeleteButton.Visible = true;
            InabilitarPacienteButton.Visible = true;
            InabilirarButtoneEspecialidad.Visible = true;
            CerrarTurnoDelete.Visible = true;

        }

        private void ocultarBotonesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DeleteButton.Visible = false;
            InabilitarPacienteButton.Visible = false;
            InabilirarButtoneEspecialidad.Visible = false;
            CerrarTurnoDelete.Visible = false;

        }

        private void modificarTurnosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmModificarTurno frmModificarTurno = new frmModificarTurno();
            frmModificarTurno.ShowDialog();
        }

        private void frmMenuMedico_Load(object sender, EventArgs e)
        {

        }

        private void informeDelMesActualToolStripMenuItem_Click(object sender, EventArgs e)
        {
        
            NegocioReporte negocioReporte = new NegocioReporte();
            try
            {
                fechaSeleccionada = DateTime.Now.Date;
                List<Reporte> reporteList=negocioReporte.ListaReporteSemanal(fechaSeleccionada);
                dgvDatos.DataSource=null;
                dgvDatos.DataSource = reporteList;
                dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex) 
            {
                throw ex;
            }
        }

        private void reporteDelMesActualToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NegocioReporte negocioReporte = new NegocioReporte();
            try
            {
                fechaSeleccionada = DateTime.Now.Date;
                List<Reporte> reporteList = negocioReporte.ListarReporteMensual(fechaSeleccionada);
                dgvDatos.DataSource = null;
                dgvDatos.DataSource = reporteList;
                dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private void reporteDelAñoActualToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NegocioReporte negocioReporte = new NegocioReporte();
            try
            {
                fechaSeleccionada = DateTime.Now.Date;
                List<Reporte> reporteList = negocioReporte.ListarReporteAnual(fechaSeleccionada);
                dgvDatos.DataSource = null;
                dgvDatos.DataSource = reporteList;
                dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private void liToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NegocioTratamiento negocioTratamiento = new NegocioTratamiento();
            try
            {
                List<Tratamiento>listPaciente= negocioTratamiento.ListarDiagnosticos();
                dgvDatos.DataSource = null;
                dgvDatos.DataSource = listPaciente;
                dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvDatos.Columns["IdPaciente"].Visible = false;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        private void seleccionarFechaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            filtrarFecha filtrarFecha = new filtrarFecha(); 
            filtrarFecha.ShowDialog();
        }

        private void generarDiagnosticoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNewHistorial frmNewHistorial = new frmNewHistorial();
            frmNewHistorial.ShowDialog();
        }

        private void modoOscuroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.Black;
        }

        private void restablecerModoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.White;
        }

        private void editarDiagnosticoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEditarDiagnostico frmEditarDiagnostico = new frmEditarDiagnostico();
            frmEditarDiagnostico.ShowDialog();
        }

        private void exportarReporteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Reporte");

                    // Encabezados
                    for (int i = 0; i < dgvDatos.Columns.Count; i++)
                    {
                        worksheet.Cell(1, i + 1).Value = dgvDatos.Columns[i].HeaderText;
                    }

                    // Filas
                    for (int i = 0; i < dgvDatos.Rows.Count; i++)
                    {
                        for (int j = 0; j < dgvDatos.Columns.Count; j++)
                        {
                            worksheet.Cell(i + 2, j + 1).Value = dgvDatos.Rows[i].Cells[j].Value?.ToString();
                        }
                    }

                    worksheet.Columns().AdjustToContents();

                    SaveFileDialog saveFileDialog = new SaveFileDialog();
                    saveFileDialog.Filter = "Excel Files|*.xlsx";
                    saveFileDialog.Title = "Guardar Reporte en Excel";
                    saveFileDialog.FileName = "Reporte.xlsx";

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        workbook.SaveAs(saveFileDialog.FileName);
                        MessageBox.Show("Reporte exportado con éxito", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al exportar: " + ex.Message);
            }
        }
    }
}