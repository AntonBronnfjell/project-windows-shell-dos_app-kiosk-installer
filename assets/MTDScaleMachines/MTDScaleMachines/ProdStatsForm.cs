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
    public partial class ProdStatsForm : Form
    {
        private SMWorker _worker;
        public ProdStatsForm(SMWorker worker)
        {
            InitializeComponent();
            _worker = worker;
            this.TopMost = true;
            LoadStats();
        }

        private DateTime GetFromDate()
        {
            var now = DateTime.Now;
            if (now.Hour >= 0 && now.Hour <= 5)// 1am and 6am
            {
                return now.AddDays(-1).Date;
            }
            else
            {
                return now.Date;
            }
        }

        private void LoadStats()
        {
            List<LineCount> results = new List<LineCount>();
            var lines = _worker.GetAllLineListItems().Payload;
            var from = GetFromDate();
            lblTodayCount.Text = "Registros del dia: " + _worker.CountScaleRecordsFromTo(from, from.AddDays(1).Date).Payload;
            foreach (var line in lines)
            {
                var count = _worker.CountScaleRecordsFromToAndLineId(from, from.AddDays(1).Date, line.Id).Payload;
                LineCount obj = new LineCount()
                {
                    Linea = line.NameE,
                    Total = ""+count
                };
                results.Add(obj);
            }
            DisplayData(results);
        }

        private void DisplayData(List<LineCount> list)
        {
            try
            {
                dataGridView1.DataSource = list;
            }
            catch (Exception ex)
            {
                return;
            }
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

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadStats();
            showMessage("Informacion actualizada...");
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ProdStatsForm_Load(object sender, EventArgs e)
        {
           
        }
    }

    public class LineCount
    {
        public string Linea { get; set; }
        public string Total { get; set; }
    }
}
