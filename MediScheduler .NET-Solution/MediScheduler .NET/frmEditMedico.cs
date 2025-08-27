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
    public partial class frmEditMedico : Form
    {
        public frmEditMedico()
        {
            InitializeComponent();
        }

        private void frmEditMedico_Load(object sender, EventArgs e)
        {

            try
            {
                NegocioMedico negocioMedico = new NegocioMedico();
                List<Medico> ListMedico = negocioMedico.ListarMedicos();
                listMedicosEdit.DataSource = ListMedico;
                listMedicosEdit.DisplayMember = "Nombre";
                listMedicosEdit.ValueMember = "Id";

                NegocioEspecialidad negocioEspecialidad = new NegocioEspecialidad();
                List<Especialidad> ListEspecialidad = negocioEspecialidad.ListarEspecialidad();
                EspecialidadEditMedico.DataSource = ListEspecialidad;
                EspecialidadEditMedico.DisplayMember = "Nombre";
                EspecialidadEditMedico.ValueMember = "Nombre";

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Medico medico = new Medico();
            NegocioMedico negocioMedico = new NegocioMedico();

            try
            {
                medico.Id = (int)listMedicosEdit.SelectedValue;
                medico.Nombre = NombreEditMedico.Text;
                medico.Apellido = ApellidoEditMedico.Text;
                medico.Matricula = MatriculaEditMedico.Text;
                medico.Especialidad = EspecialidadEditMedico.Text;
                negocioMedico.EditarMedicos(medico);
                MessageBox.Show("Medico editado con exito");
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo editar el medico");
                throw ex;
            }
        }
    }

    }

