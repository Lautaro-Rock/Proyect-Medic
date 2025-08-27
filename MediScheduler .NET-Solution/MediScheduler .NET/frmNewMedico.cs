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
    public partial class frmNewMedico : Form
    {
        public frmNewMedico()
        {
            InitializeComponent();
        }

        private void especialidadBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void frmNewMedico_Load(object sender, EventArgs e)
        {
            NegocioEspecialidad negocioEspecialidad = new NegocioEspecialidad();
            List<Especialidad> especialidades = negocioEspecialidad.ListarEspecialidad();
            try
            {
                especialidadBox.DataSource = especialidades;
                especialidadBox.DisplayMember = "Nombre";
                especialidadBox.ValueMember = "IdEspecialidad";
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        { 
            Medico Medico = new Medico();
            NegocioMedico NgvMedico = new NegocioMedico();
            NegocioEspecialidad NgvEspecialidad = new NegocioEspecialidad();
            
            try
            {
                Medico.Nombre = nameBoxDoc.Text;
                Medico.Apellido = ApellidoBox.Text;
                Medico.Matricula = MatriculaBox.Text;
                int idEspecialidad = (int)especialidadBox.SelectedValue;
                string nombreEspecialidad=NgvEspecialidad.EspecialidadBuscar(idEspecialidad);
                Medico.Especialidad = nombreEspecialidad;
                NgvMedico.AgregarMedico(Medico);
                MessageBox.Show("Médico dado de alta correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void nameBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
