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
    public partial class frmNewHistorial : Form
    {
        public frmNewHistorial()
        {
            InitializeComponent();
        }

        private void frmNewHistorial_Load(object sender, EventArgs e)
        {
            NegocioPaciente ngPaciente = new NegocioPaciente();
            try
            {
                List<Paciente> listarPaciente = ngPaciente.ListarPacientes();
                SelectPaciente.DataSource = listarPaciente;
                SelectPaciente.DisplayMember = "Nombre";
                SelectPaciente.ValueMember = "Id";

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
         
            try
            {
                NegocioPaciente ngPaciente = new NegocioPaciente();
                List<Paciente>listarPaciente = ngPaciente.ListarPacientes();
                
            }
            catch (Exception ex)
            {

                throw ex;
            }

  
        }

        private void NewDiagnostico_Click(object sender, EventArgs e)
        {
            Tratamiento tratamiento = new Tratamiento();
            NegocioTratamiento ngTratamiento = new NegocioTratamiento();

            try
            {
               tratamiento.idPaciente = (int)SelectPaciente.SelectedValue;
               tratamiento.FechaConsulta = DateDiagnostico.Value.Date;
               tratamiento.Diagnostico = DiagnosticoText.Text;
               tratamiento.TratamientoMedico = TratamientoTxt.Text;
                ngTratamiento.GenerarDiagnostico(tratamiento);
                MessageBox.Show("Diagnóstico generado con éxito");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                throw ex;
            }
        }
    }
}
