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
    public partial class ReworkOptionsForm : Form
    {
        public string ReturnValue { get; set; }

        public ReworkOptionsForm()
        {
            InitializeComponent();
        }

        private void CloseWithMessage(string msg)
        {
            this.ReturnValue = msg;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnAttachment_Click(object sender, EventArgs e)
        {
            CloseWithMessage("Attachment");
        }

        private void btnHwPack_Click(object sender, EventArgs e)
        {
            CloseWithMessage("Hardware Pack");
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            CloseWithMessage("Insert");
        }

        private void btnTube_Click(object sender, EventArgs e)
        {
            CloseWithMessage("Tube / Extensions");
        }

        private void btnHumidity_Click(object sender, EventArgs e)
        {
            CloseWithMessage("Humidity Container");
        }

        private void btnBag_Click(object sender, EventArgs e)
        {
            CloseWithMessage("Bag (vacuum)");
        }

        private void btnExtensions_Click(object sender, EventArgs e)
        {
            CloseWithMessage("Extensions");
        }

        private void btnOthers_Click(object sender, EventArgs e)
        {
            CloseWithMessage("Others");
        }

        private void btnMissingCmp_Click(object sender, EventArgs e)
        {
            CloseWithMessage("Missing Component");
        }

        private void btnNoSerial_Click(object sender, EventArgs e)
        {
            CloseWithMessage("Missing SN");
        }

        private void btnQAIssue_Click(object sender, EventArgs e)
        {
            CloseWithMessage("Quality Issue");
        }

        private void btnWrongCmp_Click(object sender, EventArgs e)
        {
            CloseWithMessage("Wrong Component");
        }
    }
}
