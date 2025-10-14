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
    public partial class OTPDetailsForm : Form
    {
        private DomainBase.ScaleReworkOTP _otp;
        public OTPDetailsForm(DomainBase.ScaleReworkOTP otp,string line)
        {
            InitializeComponent();
            this.BringToFront();
            this.TopMost = true;
            _otp = otp;
            lblLine.Text = "Linea: " + line;
            lblOTP.Text = "" + otp.OTP;
            lblExpiration.Text = "Valido Hasta: " + otp.ExpirationDate.Date.ToString("ddMMyyyy") + " a las " + otp.ExpirationHour + " hrs con " + otp.ExpirationMinute+" mins";
        }

        private void btnAcept_Click(object sender, EventArgs e)
        {
            _otp = null;
            this.Close();
        }
    }
}
