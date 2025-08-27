using ClosedXML.Excel;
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
    public partial class filtrarFecha : Form
    {
        public filtrarFecha()
        {
            InitializeComponent();
        }

        DateTime fechaFiltrada;

        private void button1_Click(object sender, EventArgs e)
        {

            try
            {
                fechaFiltrada = FechaSeleccionadaValue.Value.Date;
                NegocioReporte negocioReporte = new NegocioReporte();
                List<Reporte> lista = negocioReporte.ListarReporteFiltrado(fechaFiltrada);

                dgvFiltralFecha.DataSource = null; 
                dgvFiltralFecha.DataSource = lista;
                dgvFiltralFecha.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;


            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al filtrar por fecha: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw ex;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Reporte");

                    // Encabezados
                    for (int i = 0; i < dgvFiltralFecha.Columns.Count; i++)
                    {
                        worksheet.Cell(1, i + 1).Value = dgvFiltralFecha.Columns[i].HeaderText;
                    }

                    // Filas
                    for (int i = 0; i < dgvFiltralFecha.Rows.Count; i++)
                    {
                        for (int j = 0; j < dgvFiltralFecha.Columns.Count; j++)
                        {
                            worksheet.Cell(i + 2, j + 1).Value = dgvFiltralFecha.Rows[i].Cells[j].Value?.ToString();
                        }
                    }

                    worksheet.Columns().AdjustToContents();

                    SaveFileDialog saveFileDialog = new SaveFileDialog();
                    saveFileDialog.Filter = "Excel Files|*.xlsx";
                    saveFileDialog.Title = "Guardar Reporte en Excel";
                    saveFileDialog.FileName = "Reporte.xlsx";

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        workbook.SaveAs(saveFileDialog.FileName);
                        MessageBox.Show("Reporte exportado con éxito", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al exportar: " + ex.Message);
            }
        }
    }
}
