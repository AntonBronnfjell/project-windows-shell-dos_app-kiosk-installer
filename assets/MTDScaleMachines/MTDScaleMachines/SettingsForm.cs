using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MTDScaleMachines.DomainBase;
using MTDScaleMachines.DomainServices;

namespace MTDScaleMachines
{
    public partial class SettingsForm : Form
    {
        private int gridSelectedIndex = 0;
        private SMWorker _worker;
        private List<ScaleProduct> results;
        private List<ScaleProduct> _filteredResults;
        private ScaleProduct selectedRecord;

        public SettingsForm(SMWorker worker)
        {
            InitializeComponent();
            _worker = worker;
            results = new List<ScaleProduct>();
            _filteredResults = new List<ScaleProduct>();
            LoadData();
            selectedRecord = null;
        }

        private void initComponents()
        {
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void DisplayData(List<ScaleProduct> list)
        {
            try
            {
                _filteredResults = list;
                dataGridView.DataSource = list;
                gridSelectedIndex = -1;
            }
            catch (Exception ex)
            {
                return;
            }
        }

        private void LoadData()
        {
            var response = _worker.GetScaleproducts();
            if (response.Result == ApplicationServiceResult.Success)
            {
                results = response.Payload.ToList();
            }
            DisplayData(results);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (txtName.Text.Length > 0 && txtDescription.Text.Length > 0 && txtMaxTolerance.Text.Length > 0
                && txtMinTolerance.Text.Length > 0 && txtUPC.Text.Length > 0 && txtWeight.Text.Length > 0)
            {
                var response = new ApplicationServiceResponse(ApplicationServiceResult.Success);
                if (selectedRecord != null)
                {
                    if (selectedRecord.Id > 0)
                    {
                        selectedRecord.Name = txtName.Text.ToString();
                        selectedRecord.Code = txtUPC.Text.ToString();
                        selectedRecord.Description = txtDescription.Text.ToString();
                        selectedRecord.Weight = safeDoubleValue(txtWeight.Text.ToString());
                        selectedRecord.MinTolerance = safeDoubleValue(txtMinTolerance.Text.ToString());
                        selectedRecord.MaxTolerance = safeDoubleValue(txtMaxTolerance.Text.ToString());
                        response = _worker.ScaleProduct(selectedRecord, OperationOption.update);
                        if (response.Result == ApplicationServiceResult.Success)
                        {
                            showMessage("El registro fue actualizado exitosamente...");
                        }
                        else
                        {
                            showMessage("Ocurrio un error al intentar actualizar el registro intente de nuevo...");
                        }
                    }
                }
                else
                {
                    ScaleProduct sp = new ScaleProduct()
                    {
                        Code = txtUPC.Text.ToString(),
                        Description = txtDescription.Text.ToString(),
                        MaxTolerance = safeDoubleValue(txtMaxTolerance.Text.ToString()),
                        MinTolerance = safeDoubleValue(txtMinTolerance.Text.ToString()),
                        Name = txtName.Text.ToString(),
                        Weight = safeDoubleValue(txtWeight.Text.ToString())
                    };
                    response = _worker.ScaleProduct(sp, OperationOption.create);
                    if (response.Result == ApplicationServiceResult.Success)
                    {
                        showMessage("El registro fue agregado exitosamente....");
                    }
                    else
                    {
                        showMessage("Ocurrio un error al intentar actualizar el registro intente de nuevo...");
                    }
                }
            }
            else
            {
                showMessage("Favor de llenar todos los campos requeridos...");
            }
        }

        private void txtWeight_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
               (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            // only allow one decimal point
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void txtMaxTolerance_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
               (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            // only allow one decimal point
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void txtMinTolerance_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
               (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            // only allow one decimal point
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private double safeDoubleValue(string value)
        {
            try
            {
                if (!string.IsNullOrEmpty(value))
                {
                    return Convert.ToDouble(value);
                }
                else
                {
                    return -1.0;
                }
            }
            catch (Exception)
            {
                return -1.0;
            }
        }

        private DialogResult showMessage(string text, MessageBoxButtons buttons)
        {
            string caption = "Notificacion de sistema";
            DialogResult result;
            result = MessageBox.Show(text, caption, buttons);
            return result;
        }

        private void showMessage(string text)
        {
            string caption = "Notificacion de sistema";
            MessageBoxButtons btns = MessageBoxButtons.OK;
            DialogResult result;
            result = MessageBox.Show(text, caption, btns);
            if (result == System.Windows.Forms.DialogResult.OK)
            {
                // this.Close();
            }
        }

        private void dataGridView_SelectionChanged(object sender, EventArgs e)
        {
            var x = (System.Windows.Forms.DataGridView)(sender);
            try
            {
                gridSelectedIndex = x.CurrentRow.Index;
                if (results.Count > 0)
                {
                    selectedRecord = _filteredResults.ElementAt(gridSelectedIndex);
                    txtName.Text = selectedRecord.Name.ToString();
                    txtUPC.Text = selectedRecord.Code.ToString();
                    txtDescription.Text = selectedRecord.Description.ToString();
                    txtWeight.Text = selectedRecord.Weight.ToString();
                    txtMinTolerance.Text = selectedRecord.MinTolerance.ToString();
                    txtMaxTolerance.Text = selectedRecord.MaxTolerance.ToString();
                }
            }
            catch (Exception ex)
            {
                return;
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            selectedRecord = null;
            txtDescription.Text = String.Empty;
            txtSearch.Text = String.Empty;
            txtName.Text = String.Empty;
            txtUPC.Text = String.Empty;
            txtWeight.Text = String.Empty;
            txtMaxTolerance.Text = String.Empty;
            txtMinTolerance.Text = String.Empty;
            LoadData();
            txtSearch.Focus();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            if (results.Count > 0)
            {
                if (!string.IsNullOrEmpty(txtSearch.Text))
                {
                    var filtered = results.Where(x => x.Name.Contains(txtSearch.Text.ToUpperInvariant())).ToList();
                    DisplayData(filtered);
                    //dataGridView.DataSource = filtered;
                    //gridSelectedIndex = -1;
                }
                else
                {
                    showMessage("Para buscar es necesario ingresar informacion en el campo de busqueda...");
                }
            }
        }


        private void txtSearch_KeyUp(object sender, KeyEventArgs e)
        {
            if (results.Count > 0)
            {
                if (!string.IsNullOrEmpty(txtSearch.Text))
                {
                    var filtered = results.Where(x => x.Name.Contains(txtSearch.Text.ToUpperInvariant())).ToList();
                    DisplayData(filtered);
                    //dataGridView.DataSource = filtered;
                    //gridSelectedIndex = -1;
                }
                else
                {
                   // showMessage("Para buscar es necesario ingresar informacion en el campo de busqueda...");
                }
            }
        }

        private void btnDash_Click(object sender, EventArgs e)
        {
            ProdStatsForm psf = new ProdStatsForm(_worker);
            psf.Show();
        }
    }
}
