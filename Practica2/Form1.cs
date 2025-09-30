using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using OfficeOpenXml;

namespace Practica2
{
    public partial class CalcularNomina : Form
    {
        List<string> columnas;

        public CalcularNomina()
        {
            InitializeComponent();
            columnas = new List<String>
            {
                "Emp",
                "Nombre",
                "Apellido",
                "Rg. Hrs",
                "OT. Hrs.",
                "D Hrs.",
                 

            };
        }

        private void CalcularNomina_Load(object sender, EventArgs e)
        {
            abrirExcelToolStripMenuItem.Enabled = false;
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void abrirExcelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ofdInformacion.ShowDialog() == DialogResult.OK)
            {
                string archivo = ofdInformacion.FileName;
                CargarExcel(archivo);
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            ttsHora.Text = DateTime.Now.ToString("hh:mm:ss tt");
        }

        private void CargarExcel(string path)
        {
            DataTable dt = new DataTable();

            ExcelPackage.License.SetNonCommercialPersonal("Jose Luis Mota Espeleta");


            using (var package = new ExcelPackage(new FileInfo(path)))
            {
                if (package.Workbook.Worksheets.Count == 0)
                {
                    MessageBox.Show("El archivo de Excel no contiene hojas de trabajo.");
                    return;
                }

                ExcelWorksheet worksheet = package.Workbook.Worksheets[0];

                foreach (var col in columnas)
                {
                    dt.Columns.Add(col);
                }

                int rowCount = 0;
                for (int i = 3; i < worksheet.Dimension.End.Row; i++)
                {
                    if (worksheet.Cells[i, 1].Text == "")
                        break;
                    else
                        rowCount = rowCount + 1;
                }
                rowCount = rowCount + 3;
                for (int i = 3; i < rowCount; i++)
                {
                    DataRow row = dt.NewRow();
                    for (int j = 1; j < dt.Columns.Count + 1; j++)
                    {
                        if (worksheet.Cells[i, j].Text == "")
                            break;
                        row[j - 1] = worksheet.Cells[i, j].Text;
                        if (j == 2)
                        {
                            string[] partes = SepararNombre(worksheet.Cells[i, j].Text);
                            row[1] = partes[1];
                            row[2] = partes[0];
                            j++;
                        }
                    }
                    dt.Rows.Add(row);
                }
            }

            // Mostrar los datos originales
            dgvInfo.Rows.Add(dt.Rows.Count);

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                for (int j = 0; j < 6; j++)
                {
                    dgvInfo.Rows[i].Cells[j].Value = dt.Rows[i][j].ToString();
                }
            }

            
            CalcularCostos();
        }

        private string[] SepararNombre(string nombreCompleto)
        {
            if (string.IsNullOrWhiteSpace(nombreCompleto))
                return new string[] { "", "" };

            string[] partes = nombreCompleto.Split(',');
            if (partes.Length >= 2)
            {
                string apellido = partes[0].Trim();
                string nombre = partes[1].Trim();
                return new string[] { apellido, nombre };
            }
            else
            {
                return new string[] { partes[0].Trim(), "" };
            }
        }

        private void CalcularCostos()
        {
            if (!File.Exists("costos.json"))
            {
                MessageBox.Show("No se encontró el archivo de costos.");
                return;
            }

            string json = File.ReadAllText("costos.json");
            var costo = JsonConvert.DeserializeObject<Horas>(json);

            dgvCalculos.Rows.Clear();

            foreach (DataGridViewRow row in dgvInfo.Rows)
            {
                if (row.IsNewRow) continue;
                if (row.Cells[0].Value == null || string.IsNullOrWhiteSpace(row.Cells[0].Value.ToString()))
                    continue;

                string empleado = $"{row.Cells["Nombre"].Value} {row.Cells["Apellido"].Value}";

                double rgHrs = double.TryParse(row.Cells[3].Value?.ToString(), out double r) ? r : 0;
                double otHrs = double.TryParse(row.Cells[4].Value?.ToString(), out double o) ? o : 0;
                double dHrs = double.TryParse(row.Cells[5].Value?.ToString(), out double d) ? d : 0;

                double costoRg = rgHrs * costo.RegHr;
                double costoOt = otHrs * costo.OTHr;
                double costoD = dHrs * costo.DHr;
                

                dgvCalculos.Rows.Add(costoRg, costoOt, costoD);
            }

        }

        private void LimpiarFormulario()
        {
            dgvInfo.DataSource = null;
            dgvCalculos.DataSource = null;

            txtReg.Clear();
            txtOT.Clear();
            txtD.Clear();

            abrirExcelToolStripMenuItem.Enabled = false;
        }

        private void btnReinicio_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Horas costo = new Horas
                {
                    RegHr = double.Parse(txtReg.Text),
                    OTHr = double.Parse(txtOT.Text),
                    DHr = double.Parse(txtD.Text)
                };

                string json = JsonConvert.SerializeObject(costo, Formatting.Indented);
                File.WriteAllText("costos.json", json);

                MessageBox.Show("Archivo guardado correctamente.");
                abrirExcelToolStripMenuItem.Enabled = true;
            }
            catch (FormatException)
            {
                MessageBox.Show("Error en el formato de los datos. Asegúrese de ingresar números válidos.");
            }
        }
    }
}
