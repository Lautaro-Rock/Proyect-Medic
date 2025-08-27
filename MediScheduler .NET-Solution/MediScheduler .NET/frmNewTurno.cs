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
    public partial class frmNewTurno : Form
    {
        public frmNewTurno()
        {
            InitializeComponent();
        }

        private void frmNewTurno_Load(object sender, EventArgs e)
        {
            NegocioPaciente ngPaciente = new NegocioPaciente();
            List<Paciente> listaPaciente = listaPaciente = ngPaciente.ListarPacientes();

            NegocioEspecialidad ngEspecialidad = new NegocioEspecialidad();
            List<Especialidad> listaEspecialidad = ngEspecialidad.ListarEspecialidad();
            try
            {
                pacienteList.DataSource = listaPaciente;
                pacienteList.DisplayMember = "Nombre";
                pacienteList.ValueMember = "Id";

                especialidadList.DataSource = listaEspecialidad;
                especialidadList.DisplayMember = "Nombre";
                especialidadList.ValueMember = "IdEspecialidad";
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        int idEspecialidadFiltrada;

        private void button1_Click(object sender, EventArgs e)
        {
            NegocioMedico ngMedico = new NegocioMedico();

            try
            {
                idEspecialidadFiltrada = (int)especialidadList.SelectedValue;
                string EspecialidadFiltrada = ngMedico.ListarMedicosPorEspecialidad(idEspecialidadFiltrada);
                List<Medico> listaMedico = ngMedico.ListarMedicosPorNombre(EspecialidadFiltrada);

                listMedico.DataSource = listaMedico;
                listMedico.DisplayMember = "Nombre";
                listMedico.ValueMember = "Id";

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Turno turno = new Turno();
            NegocioTurno ngTurno = new NegocioTurno();

            try
            {
                turno.IdPaciente = (int)pacienteList.SelectedValue;
                turno.IdMedico = (int)listMedico.SelectedValue;
                turno.Fecha = DateTurno.Value;
                turno.Estado = true;
                turno.Precio =numericCosto.Value;
                ngTurno.AgregarTurno(turno);

                MessageBox.Show("Turno agendado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo agendar el turno.\nDetalle: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }

        }
    }
}
