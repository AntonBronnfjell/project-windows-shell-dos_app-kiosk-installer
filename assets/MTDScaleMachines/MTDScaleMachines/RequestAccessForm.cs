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
    public partial class RequestAccessForm : Form
    {
        public RequestAccessForm()
        {
            InitializeComponent();
            this.TopMost=true;
            this.CenterToScreen();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text.ToString().Equals("sc0131$"))
            {
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                txtPassword.Clear();
                MessageBox.Show("Invalid password");
                txtPassword.Focus();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                if (txtPassword.Text.ToString().Equals("sc0131$"))
                {
                    this.DialogResult = DialogResult.OK;
                }
                else
                {
                    txtPassword.Clear();
                    MessageBox.Show("Invalid password");
                    txtPassword.Focus();
                }
            }
        }
    }
}
