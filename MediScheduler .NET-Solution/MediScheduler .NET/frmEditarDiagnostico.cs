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
    public partial class frmEditarDiagnostico : Form
    {
        public frmEditarDiagnostico()
        {
            InitializeComponent();
        }

        private void frmEditarDiagnostico_Load(object sender, EventArgs e)
        {
            NegocioTratamiento negocioTratamiento = new NegocioTratamiento(); 
                
            try
            {
                List<Tratamiento> tratamientos = negocioTratamiento.ListarDiagnosticos();
                SelectDiagnostico.DataSource = tratamientos;
                SelectDiagnostico.DisplayMember = "Paciente";
                SelectDiagnostico.ValueMember = "IdHistorial";
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            NegocioTratamiento negocioTratamiento = new NegocioTratamiento();
            Tratamiento tratamiento = new Tratamiento();

            try
            {
                tratamiento.IdHistorial = (int)SelectDiagnostico.SelectedValue;
                tratamiento.FechaConsulta = DateTimeSelect.Value.Date;
                tratamiento.Diagnostico = DiagnosticoSelect.Text;
                tratamiento.TratamientoMedico = DiagnosticoSelect2.Text;
                negocioTratamiento.EditarDiagnostico(tratamiento);
                MessageBox.Show("Diagnóstico editado con éxito");

            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo editar el diagnóstico");
                throw ex;
            }
        }
    }
}
