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
    public partial class SearchSerialNumberForm : Form
    {
        private SMWorker _worker;

        public SearchSerialNumberForm(SMWorker worker)
        {
            InitializeComponent();
            this.BringToFront();
            this.TopMost = true;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            _worker = worker;
        }

        private void DisplayReworks(List<DomainBase.ScaleReworksListItem> scaleReworks)
        {
            try
            {
                var toList = from v in scaleReworks
                             select new
                             {
                                 ID = v.Id,
                                 LINEA = v.Line,
                                 SN = v.SerialNumber,
                                 MODELO = v.PartNumber,
                                 FECHA_SCAN = v.Timestamp,
                                 UPC = v.CurrentUPC,
                                 FECHA_RETRABAJO = v.ReworkDate,
                                 TIPO_RETRABAJO = v.ReworkType,
                                 RETRABAJO_CREADO_POR = v.ReworkCreatedBy,
                                 PESO_SPEC = v.ExpectedWeight,
                                 PESO = v.ScaleWeight,
                                 ES_VALIDO = v.IsValidToSpec ? "SI" : "NO"
                             };
                if (toList != null)
                {
                    dataGridView2.DataSource = toList.ToList();
                }
            }
            catch (Exception)
            {
                return;
            }
        }

        private void DisplayRecords(List<DomainBase.ScaleRecordsListItem> scaleRecords)
        {
            try
            {
                var toList = from v in scaleRecords
                             select new
                             {
                                 ID = v.Id,
                                 HISTORICO = v.IsUnrecognizedItem.Value ? "NO RECONOCIDO" : "RECONOCIDO",
                                 LINEA = v.Line,
                                 SN = v.SerialNumber,
                                 MODELO = v.PartNumber,
                                 FECHA_SCAN = v.Timestamp,
                                 UPC = v.CurrentUPC,
                                 SCHEDULE = v.Schedule,
                                 PESO_SPEC = v.ExpectedWeight,
                                 PESO = v.ScaleWeight,
                                 ES_VALIDO = v.IsValidToSpec ? "SI" : "NO"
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

        private void btnSearch_Click(object sender, EventArgs e)
        {
            var sn = txtSerialNumber.Text;
            if (!string.IsNullOrEmpty(sn))
            {
                var recordResponse = _worker.RetrieveScaleRecordListItemBySerialNumber(sn);
                if (recordResponse.Result == ApplicationServiceResult.Success)
                {
                    DisplayRecords(recordResponse.Payload.ToList());
                }
                var reworksResponse = _worker.RetrieveScaleReworksListItemsOfSerialNumber(sn);
                if (reworksResponse.Result == ApplicationServiceResult.Success)
                {
                    DisplayReworks(reworksResponse.Payload.ToList());
                }
            }
            else
            {
                displayMessage("Ingresa numero de serie...");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
