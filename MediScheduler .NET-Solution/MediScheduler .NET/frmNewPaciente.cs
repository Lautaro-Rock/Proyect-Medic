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
    public partial class frmNewPaciente : Form
    {
        public frmNewPaciente()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Paciente Paciente = new Paciente();
            NegocioPaciente NgvPaciente = new NegocioPaciente();
            try
            {
                Paciente.Nombre = NombrePaciente.Text;
                Paciente.Apellido = ApellidoPaciente.Text;
                Paciente.Telefono = TelPaciente.Text;
                Paciente.DNI = DniPaciente.Text;
                Paciente.Direccion = DireccionPaciente.Text;
                Paciente.FechaNacimiento = dateTimePicker1.Value;
                NgvPaciente.AgregarPaciente(Paciente);
                MessageBox.Show("Paciente dado de alta correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private void frmNewPaciente_Load(object sender, EventArgs e)
        {

        }
    }
}
