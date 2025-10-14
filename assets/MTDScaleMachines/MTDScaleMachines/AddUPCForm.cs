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
    public partial class AddUPCForm : Form
    {
        SMWorker workerReference;
        
        public AddUPCForm(string itemNumber,SMWorker worker)
        {
            InitializeComponent();
            this.TopMost = true;
            txtUPC.BackColor = Color.Red;
            txtMaxTolerance.BackColor = Color.Red;
            txtMinTolerance.BackColor = Color.Red;
            txtDescription.BackColor = Color.Red;
            txtWeight.BackColor = Color.Red;
            workerReference = worker;
            txtItemNumber.Text = itemNumber;
            txtUPC.Focus();
        }

        private void btnSaveRecord_Click(object sender, EventArgs e)
        {
            if(txtUPC.Text.Length>0&&txtMaxTolerance.Text.Length>0&&txtMinTolerance.Text.Length>0
                && txtDescription.Text.Length > 0 && txtWeight.Text.Length > 0)
            {

             var response = workerReference.ScaleProduct(new DomainBase.ScaleProduct()
                {
                    Code = txtUPC.Text,
                    Description = txtDescription.Text,
                    MaxTolerance = safeDoubleValue(txtMaxTolerance.Text),
                    MinTolerance = safeDoubleValue(txtMinTolerance.Text),
                    Name = txtItemNumber.Text,
                    Weight = safeDoubleValue(txtWeight.Text),
                }, OperationOption.create);
             if (response.Result == ApplicationServiceResult.Success)
             {
                 displayMessage("Nuevo registro agregado al sistema, oprima actualizar para cargar los resultados");
                 this.Close();
             }
             else
             {
                 displayMessage("Ocurrio un error al guardar la informacion, por favor intente de nuevo");
             }
            }
            else
            {
                displayMessage("Favor de llenar todos los campos");
            } 
        }

        private void displayMessage(string msg)
        {
            MessageBox.Show(msg, "Falla en el Sistema", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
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

        private void txtUPC_KeyPress(object sender, KeyPressEventArgs e)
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
    }
}
