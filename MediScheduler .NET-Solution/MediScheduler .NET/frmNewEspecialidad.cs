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
    public partial class frmNewEspecialidad : Form
    {
        public frmNewEspecialidad()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Especialidad Especialidad = new Especialidad();
            NegocioEspecialidad NegocioEspecialidad = new NegocioEspecialidad();
            try
            {
                Especialidad.Nombre = NombreEspecialidad.Text;
                Especialidad.Descripcion = DescEspecialidad.Text;
                Especialidad.Activo = true;
                NegocioEspecialidad.AgregarEspecialidad(Especialidad);
                MessageBox.Show("Especialidad dada de alta correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
