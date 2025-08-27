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
    public partial class frmEditEspecialidad : Form
    {
        public frmEditEspecialidad()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void frmEditEspecialidad_Load(object sender, EventArgs e)
        {
            try
            {
                NegocioEspecialidad negocioEspecialidad = new NegocioEspecialidad();
                List<Especialidad> listaEspecialidades = negocioEspecialidad.ListarEspecialidad();
                ListEspecialidad.DataSource = listaEspecialidades;
                ListEspecialidad.ValueMember = "IdEspecialidad";
                ListEspecialidad.DisplayMember = "Nombre";
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private void EditarEspecialidad_Click(object sender, EventArgs e)
        {
            Especialidad especialidad = new Especialidad();
            NegocioEspecialidad negocioEspecialidad = new NegocioEspecialidad();    
            try
            {
                especialidad.IdEspecialidad=(int)ListEspecialidad.SelectedValue;
                especialidad.Nombre = nameEspecialidad.Text;
                especialidad.Descripcion = descripcionEspecialidad.Text;
                negocioEspecialidad.ModificarEspecialidad(especialidad);    
                MessageBox.Show("Especialidad modificada con exito");
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo modificar la especialidad");    
                throw ex;
            }
        }
    }
}
