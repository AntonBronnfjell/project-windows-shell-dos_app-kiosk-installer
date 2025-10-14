using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MTDScaleMachines
{
    public partial class ViewOTPSForm : Form
    {
        private SMWorker _worker;
        private List<DomainBase.Line> availableLines;
        private DomainBase.Line _selectedLine;

        public ViewOTPSForm(SMWorker worker)
        {
            InitializeComponent();
            this.BringToFront();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            this.TopMost = true;
            _worker = worker;
            getProductionLines();
            _selectedLine = null;
        }

        private void DisplayData(List<DomainBase.ScaleReworkOTPSListItem> results)
        {
            try
            {
                if (results.Count == 0)
                {
                    displayMessage("No se encontraron resultados...");
                    return;
                }
                var toList = from v in results
                             select new
                             {
                                 ID = v.Id,
                                 LINEA = v.Name,
                                 MODELO = v.ItemNumber,
                                 EXPIRA = v.ExpirationDate.Date,
                                 HORA = v.ExpirationHour,
                                 MINUTO = v.ExpirationMinute,
                                 STATUS = v.IsExpired ? "EXPIRADO" : "ACTIVO",                                 
                                 OTP = v.OTP,
                                 CREADO = v.CreatedBy
                             };
                if (toList != null)
                {
                    dataGridView1.DataSource = toList.ToList();
                }
            }
            catch (Exception)
            {
                return;
            }
        }

        private void displayMessage(string msg)
        {
            MessageBox.Show(msg, "Falla en el Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void getProductionLines()
        {
            try
            {
                var linesResponse = _worker.GetAllLineListItems();
                if (linesResponse.Result == ApplicationServiceResult.Success)
                {
                    availableLines = linesResponse.Payload.ToList();
                    foreach (var line in availableLines)
                    {
                        comboLines.Items.Add(line.Alias);
                    }
                }
                else
                {
                    // displayMessage("Error ocurrido al obtener las lineas");
                }
            }
            catch (Exception ex)
            {
                displayMessage("get lines" + ex.Message + " " + ex.InnerException);
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string access = txtPassword.Text.Trim();
            if (!string.IsNullOrEmpty(access))
            {
                var user = _worker.RetrieveScaleUserAccessByAccess(access);
                if (user.Result == ApplicationServiceResult.Success)
                {
                    if (_selectedLine != null)
                    {
                        var response = _worker.RetrieveScaleReworkOTPSForLineId(_selectedLine.Id);
                        if (response.Result == ApplicationServiceResult.Success)
                        {
                            DisplayData(response.Payload.ToList());
                        }
                    }
                    else
                    {
                        displayMessage("Seleccionar linea...");
                        return;
                    }
                }
                else
                {
                    displayMessage("Acceso Invalido...");
                    txtPassword.Text = String.Empty;
                    txtPassword.Focus();
                    return;
                }
            }
            else
            {
                displayMessage("Ingresar Acceso...");
            }
        }

        private void comboLines_SelectedIndexChanged(object sender, EventArgs e)
        {
            var lineName = comboLines.SelectedItem.ToString();
            foreach (var line in availableLines)
            {
                if (line.Alias.Equals(lineName, StringComparison.InvariantCultureIgnoreCase))
                {
                    _selectedLine = line;
                    break;
                }
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
