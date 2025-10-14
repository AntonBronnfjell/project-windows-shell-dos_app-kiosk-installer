using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MTDScaleMachines
{
    public partial class RequestOTPAccessForm : Form
    {
        private DomainBase.Line _selectedLine;
        private SMWorker _worker;
        public DomainBase.ScaleReworkOTPSListItem _lastScaleReworkOTP;

        public RequestOTPAccessForm(SMWorker worker, DomainBase.Line selectedLine)
        {
            InitializeComponent();
            this.BringToFront();
            this.TopMost = true;
            _worker = worker;
            _selectedLine = selectedLine;
            _lastScaleReworkOTP = null;
            txtOTP.Focus();
        }

        private void btnVerify_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtOTP.Text))
            {
                displayMessage("Acceso OTP requerido...");
                return;
            }
            var otp = Convert.ToInt32(txtOTP.Text.Trim());

            var lastLineOTPResponse = _worker.RetrieveActiveScaleReworkOTPSForLineId(_selectedLine.Id);
            if (lastLineOTPResponse.Result == ApplicationServiceResult.Success)
            {
                foreach (var record in lastLineOTPResponse.Payload.ToList())
                {
                    if (record.OTP == otp)
                    {
                        if (!record.IsExpired)
                        {
                            _lastScaleReworkOTP = record;
                            Trace.TraceInformation("Entered OTP :" + otp + " by :" + _lastScaleReworkOTP.CreatedBy + " line :" + _lastScaleReworkOTP.Name + " Timestamp : " + DateTime.Now);
                            Trace.Flush();
                            break;
                        }
                        else
                        {
                            displayMessage("Acceso OTP esta expirado...");
                        }
                    }
                }
                if (_lastScaleReworkOTP != null)
                {
                    //displayMessage("Acceso OTP valido modo Retrabajo activado");
                    this.Close();
                }
                else
                {
                    displayMessage("acceso OTP NO valido intente de nuevo...");
                    txtOTP.Text = String.Empty;
                    txtOTP.Focus();
                }
            }
        }

        private void displayMessage(string msg)
        {
            MessageBox.Show(msg, "Falla en el Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtOTP_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
