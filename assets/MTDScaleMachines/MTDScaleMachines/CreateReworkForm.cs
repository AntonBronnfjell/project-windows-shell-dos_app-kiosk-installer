using MTDScaleMachines.DomainBase;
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
    public partial class CreateReworkForm : Form
    {
        private SMWorker _worker;
        private List<DomainBase.Line> availableLines;
        private static readonly List<int> _hours = new List<int>() { 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 0, 1, 2, 3, 4, 5, 6 };
        private static readonly List<int> _mins = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32, 33, 34, 35, 36, 37, 38, 39, 40, 41, 42, 43, 44, 45, 46, 47, 48, 49, 50, 51, 52, 53, 54, 55, 56, 57, 58, 59 };
        private static readonly List<string> reworkOptions = new List<string>(){
            "Accesorio (Attachment)","Humedad Contenedor","Paquete (Hardware pack)","Bolsa (aspiradora)","Carton (insert)","Extensiones","Tubo/Extension","Componente faltante","Unidad sin serie","Problema de Calidad","Componente equivocado"
        };
        private DomainBase.ScaleOTP _scaleOTP;
        private DomainBase.ScaleReworkOTP _scaleReworkOTP;
        private DomainBase.ScaleReworkIdentifier _scaleReworkIdentifier;
        private string _partNumber;
        private DomainBase.Line _selectedLine;
        private List<DomainBase.ScaleProduct> _scaleProducts;

        public CreateReworkForm(SMWorker worker)
        {
            InitializeComponent();
            this.BringToFront();
            this.TopMost = true;
            _worker = worker;
            _scaleOTP = new ScaleOTP();
            _scaleReworkOTP = new ScaleReworkOTP();
            _scaleReworkOTP.ExpirationHour = -1;
            _scaleReworkOTP.ExpirationMinute = -1;
            _selectedLine = new Line();
            _scaleReworkIdentifier = new ScaleReworkIdentifier();
            InitComponents();
        }

        public void InitComponents()
        {
            comboHrs.Items.Clear();
            foreach (var h in _hours)
            {
                comboHrs.Items.Add(h);
            }
            comboMins.Items.Clear();
            foreach (var m in _mins)
            {
                comboMins.Items.Add(m);
            }
            comboRwkMotives.Items.Clear();
            foreach (var rwk in reworkOptions)
            {
                comboRwkMotives.Items.Add(rwk);
            }
            getProductionLines();
            getItemNumbers();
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

        private void getItemNumbers()
        {
            try
            {
                var itemsResponse = _worker.GetScaleproducts();
                if (itemsResponse.Result == ApplicationServiceResult.Success)
                {
                    _scaleProducts = itemsResponse.Payload.ToList();
                    foreach (var product in _scaleProducts)
                    {
                        comboItemNumbers.Items.Add(product.Name);
                    }
                }
            }
            catch (Exception ex)
            {
                displayMessage("get scale products " + ex.Message + " " + ex.InnerException);
            }
        }

        private void displayMessage(string msg)
        {
            MessageBox.Show(msg, "Falla en el Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ClearSeleccions()
        {
            _scaleOTP = new ScaleOTP();
            _scaleReworkIdentifier = new ScaleReworkIdentifier();
            _scaleReworkOTP = new ScaleReworkOTP();
            _selectedLine = new Line();
            InitComponents();
            txtPassword.Text = String.Empty;
            dateTimePicker1.Value = DateTime.Now;
        }

        private ApplicationServiceResponse<string> ValidateExpirationDate(DateTime expirationDate, int hour, int min)
        {
            var today = DateTime.Now;
            //hour can't be unselected 
            if(hour==-1){
                return new ApplicationServiceResponse<string>(ApplicationServiceResult.InvalidOperation,"Debe seleccionar hora de expiracion...");
            }
            //min can't be unselected
            if(min==-1){
                return new ApplicationServiceResponse<string>(ApplicationServiceResult.InvalidOperation,"Debe seleccionar el minuto de expiracion...");
            }
            // expiration date set as previous current date
            if (expirationDate.Date < today.Date)
            {
                return new ApplicationServiceResponse<string>(ApplicationServiceResult.InvalidOperation, "La fecha seleccionada no puede ser menor a la fecha actual...");
            }
            //hour is previous on same day 
            if (hour < today.Hour)
            {
                if(expirationDate.Date == today.Date){
                    return new ApplicationServiceResponse<string>(ApplicationServiceResult.InvalidOperation, "La hora seleccionada no puede ser menor a la hora actual...");
                }
            }
            //min is previous current date
            if(expirationDate.Date == today.Date && hour == today.Hour){
                if(min < today.Minute){
                    return new ApplicationServiceResponse<string>(ApplicationServiceResult.InvalidOperation,"El minuto no puede ser previo al tiempo actual...");
                }
            }
            //tokens can't be created for above 2 days
            if(expirationDate.Date.Subtract(today.Date).TotalDays>2){
                return new ApplicationServiceResponse<string>(ApplicationServiceResult.InvalidOperation,"Acceso OTP no puede ser mayor a 2 dias...");
            }
            //TODO think about more corner cases on dates
            return new ApplicationServiceResponse<string>(ApplicationServiceResult.Success,String.Empty);
        }

        private void BtnGenOTP_Click(object sender, EventArgs e)
        {
            string access = txtPassword.Text.Trim();
            DateTime selectedDate = dateTimePicker1.Value;
            if (!string.IsNullOrEmpty(access))
            {
                var user = _worker.RetrieveScaleUserAccessByAccess(access);
                if (user.Result == ApplicationServiceResult.Success)
                {
                    if (string.IsNullOrEmpty(_partNumber))
                    {
                        displayMessage("Debe seleccionar numero de parte...");
                        return;
                    }
                    else
                    {
                        var validationResponse = ValidateExpirationDate(selectedDate,_scaleReworkOTP.ExpirationHour,_scaleReworkOTP.ExpirationMinute);
                        if (validationResponse.Result!=ApplicationServiceResult.Success)
                        {
                            displayMessage(validationResponse.Payload);
                            return;
                        }
                        else
                        {
                            if (string.IsNullOrEmpty(_selectedLine.NameE))
                            {
                                displayMessage("Debe seleccionar linea...");
                                return;
                            }
                            else
                            {
                                if (string.IsNullOrEmpty(_scaleReworkIdentifier.ReworkType))
                                {
                                    displayMessage("Debe seleccionar el motivo de retrabajo...");
                                    return;
                                }
                                else
                                {
                                    _scaleReworkIdentifier.Identifier = "R" + DateTime.Now.Month + "" + DateTime.Now.Day + "" + DateTime.Now.Hour + "" + DateTime.Now.Minute + "" + _partNumber;
                                    _scaleReworkIdentifier.IsActive = true;
                                    _scaleReworkIdentifier.ItemNumber = _partNumber;
                                    _scaleReworkIdentifier.CreatedDate = DateTime.Now;
                                    _scaleReworkIdentifier.ArchivedDate = selectedDate;

                                    var rwkResponse = _worker.CreateScaleReworkIdentifier(_scaleReworkIdentifier);
                                    if (rwkResponse.Result == ApplicationServiceResult.Success)
                                    {
                                        _scaleReworkIdentifier = rwkResponse.Payload;
                                        //gen OTP
                                        var newOTPResponse = _worker.RetrieveNewScaleOTP();
                                        if (newOTPResponse.Result == ApplicationServiceResult.Success)
                                        {
                                            _scaleOTP = newOTPResponse.Payload;
                                            _scaleReworkOTP.CreatedByUserId = user.Payload.Id;
                                            _scaleReworkOTP.CreatedDate = DateTime.Now;
                                            _scaleReworkOTP.ExpirationDate = selectedDate;
                                            _scaleReworkOTP.IsExpired = false;
                                            _scaleReworkOTP.LineId = _selectedLine.Id;
                                            _scaleReworkOTP.OTP = _scaleOTP.OTP;
                                            _scaleReworkOTP.ReworkId = _scaleReworkIdentifier.Id;
                                            var scaleRwkOTPResponse = _worker.CreateScaleReworkOTP(_scaleReworkOTP);
                                            if (scaleRwkOTPResponse.Result == ApplicationServiceResult.Success)
                                            {
                                                OTPDetailsForm od = new OTPDetailsForm(scaleRwkOTPResponse.Payload, _selectedLine.NameE);
                                                od.FormClosed += new FormClosedEventHandler((s, a) =>
                                                {
                                                    InitComponents();
                                                    this.Close();
                                                });
                                                BtnGenOTP.Enabled = false;
                                                BtnCancel.Enabled = false;
                                                od.Show();
                                            }
                                            else
                                            {
                                                displayMessage("Error al generar OTP de retrabajo...");
                                                return;
                                            }
                                        }
                                        else
                                        {
                                            displayMessage("Error al generar acceso OTP");
                                            return;
                                        }
                                    }
                                    else
                                    {
                                        displayMessage("Error al registrar retrabajo...");
                                        return;
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    displayMessage("Acceso Invalido, intente de nuevo...");
                    return;
                }
            }
            else
            {
                displayMessage("Codigo de accesso es requerido...");
            }
            //validar que no haya otro OTP activo o que la fecha del que se va a crear sea despues de la expiracion del que ya esta
            // o decidir no validarlo
            //validar password
            //crear retrabajo
            //generar otp
            //abrir ventana de resultados
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void comboItemNumbers_SelectedIndexChanged(object sender, EventArgs e)
        {
            _partNumber = comboItemNumbers.SelectedItem.ToString();
        }

        private void comboHrs_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboHrs.SelectedIndex >= 0)
            {
                _scaleReworkOTP.ExpirationHour = Convert.ToInt32(comboHrs.SelectedItem.ToString());
            }
        }

        private void comboMins_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboMins.SelectedIndex >= 0)
            {
                _scaleReworkOTP.ExpirationMinute = Convert.ToInt32(comboMins.SelectedItem.ToString());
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

        private void comboRwkMotives_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                _scaleReworkIdentifier.ReworkType = comboRwkMotives.SelectedItem.ToString();
            }
            catch (Exception)
            {
                return;
            }
        }
    }
}
