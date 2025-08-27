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
    public partial class frmEditPaciente : Form
    {
        public frmEditPaciente()
        {
            InitializeComponent();
        }

        private void frmEditPaciente_Load(object sender, EventArgs e)
        {
            try
            {
                NegocioPaciente negocioPaciente= new NegocioPaciente();
                List<Paciente>lista= negocioPaciente.ListarPacientes();
                editPaciente.DataSource = lista;
                editPaciente.DisplayMember = "Nombre";
                editPaciente.ValueMember = "Id";
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Paciente paciente = new Paciente();
            NegocioPaciente negocioPaciente = new NegocioPaciente();
            try
            {
                paciente.Id = (int)editPaciente.SelectedValue;
                paciente.Nombre = nombreEditPaciente.Text;
                paciente.Apellido = apellidoEditPaciente.Text;
                paciente.Telefono = telEditPaciente.Text;
                paciente.DNI = dniEditPaciente.Text;
                paciente.Direccion = direccionEditPaciente.Text;
                paciente.FechaNacimiento = dateTimePaciente.Value;
                negocioPaciente.ModificarPaciente(paciente);
                MessageBox.Show("Paciente modificado con exito");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                throw ex;
            }
        }
    }
}
