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
    public partial class frmModificarTurno : Form
    {
        public frmModificarTurno()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void frmModificarTurno_Load(object sender, EventArgs e)
        {
            try
            {
                NegocioMedico negocioMedico = new NegocioMedico();
                List<Medico> listaMedicos = negocioMedico.ListarMedicos();  
                medicosList.DataSource = listaMedicos;
                medicosList.DisplayMember = "Nombre";
                medicosList.ValueMember = "Id";

                NegocioTurno negocioTurno = new NegocioTurno();
                List<Turno> listaTurnos = negocioTurno.ListarTurnos();
                selectTurno.DataSource = listaTurnos;
                selectTurno.DisplayMember = "Identificador";
                selectTurno.ValueMember = "Identificador";
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private void editTurno_Click(object sender, EventArgs e)
        {
            try
            {
                NegocioTurno negocioTurno = new NegocioTurno();
                Turno turno = new Turno();
                turno.Identificador = (int)selectTurno.SelectedValue;
                turno.IdMedico = (int)medicosList.SelectedValue;
                turno.Fecha = dateTimePicker1.Value;
                negocioTurno.EditarTurno(turno);
                MessageBox.Show("Turno modificado con exito");
            }
            catch (Exception ex)
            {

                MessageBox.Show("Error al modificar el turno");
                throw ex;
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
