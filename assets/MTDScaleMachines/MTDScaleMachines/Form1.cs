using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Practices.Unity;
using System.IO.Ports;
using System.Management;
using System.IO;
using System.Threading;
using System.Security.Permissions;
using System.Net;
using System.Timers;
using Microsoft.Win32;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using MTDScaleMachines.Infrastructure;
using MTDScaleMachines.DomainServices;
using MTDScaleMachines.DomainBase;
using System.Diagnostics;

namespace MTDScaleMachines
{
    public partial class Form1 : Form
    {
        private SMWorker worker;
        private InfrastructureWorker infrastructure;
        private IUnityContainer container;
        private List<string> availablePorts = SerialPort.GetPortNames().ToList<string>();
        private List<Line> availableLines;
        private Line selectedLine;
        private string currentModel = String.Empty;
        private string currentUPC = String.Empty;
        private string selectedPort = String.Empty;
        private string portSelection = String.Empty;
        private bool isRework = false;
        private static Color _backgroundWindowColor = (Color)System.Drawing.SystemColors.Window;
        private System.Timers.Timer updateTimer;
        //private System.Timers.Timer updateScreenWeight;
        private System.Timers.Timer updateProductionItemsTimer;
        private System.Timers.Timer pushOfflinePendingTimer;
        private bool isMainOperationWorking = false;
        private List<ScaleRecord> failedRecords;
        private ApplicationServiceResponse<string> readPortResponse;
        private List<ProductionScreenListItem> todayProductionScreenItems;
        private List<ProductionScreenListItem> lineProductionScreenListItems;
        private List<ScaleProduct> scaleproducts;
        private static readonly List<string> reworkOptions = new List<string>(){
            "Accesorio (Attachment)","Humedad Contenedor","Paquete (Hardware pack)","Bolsa (aspiradora)","Carton (insert)","Extensiones","Tubo/Extension"
        };
        private SettingsForm settingsForm;
        private bool _requestingUPCFormVisible = false;
        private static ListBoxLog listBoxLog;
        private bool _canScanPort = false;
        private bool _cannotScanNotifiedFirstTime = true;
        private int goodCounter = 0;
        private int badCounter = 0;
        private bool _isOffline = false;

        private Thread _updateWeightThread;
        private Thread _updateModelRunningThread;
        private Thread _updateProductionItemsThread;
        private Thread _pushOfflinePendingThread;
        private int _updateProductionItemsTickCounter = 0;
        private System.Timers.Timer _updateTickThread;

        //OTP region
        private DomainBase.ScaleReworkOTPSListItem _selectedScaleReworkOTPListItem;

        public Form1()
        {
            InitializeComponent();
            Trace.TraceInformation("Scale started at: " + DateTime.Now);
            Trace.Flush();
            initComponents();
            loadData();
            txtOnline.BackColor = Color.SteelBlue;
            txtOnline.TextAlign = HorizontalAlignment.Center;
            txtOnline.Text = "En linea";
            _isOffline = false;
            _selectedScaleReworkOTPListItem = null;
            lblOTP.Visible = false;
            txtOnline.ForeColor = Color.White;
            this.button1.Visible = false;
            this.btn.Visible = false;
            _updateWeightThread = new Thread(scanThread);
            _updateWeightThread.Start();

            //updateTimer updates model running for line from existing production items
            updateTimer = new System.Timers.Timer(60000);
            updateTimer.Enabled = true;
            updateTimer.AutoReset = true;
            updateTimer.Elapsed += new System.Timers.ElapsedEventHandler(OnTimer);
            //updateTimer.Interval = 60000;
            //updateTimer.Tick += new EventHandler(OnTimer);
            updateTimer.Start();
            ////updateScreenWeight timer updates scale data received 
            //updateScreenWeight = new Timer();
            //updateScreenWeight.Interval = 1000;
            //updateScreenWeight.Tick += new EventHandler(OnScaleTimer);
            //updateScreenWeight.Start();
            //updateProductionItemsTimer
            updateProductionItemsTimer = new System.Timers.Timer(120000);//2 mins
            updateProductionItemsTimer.Enabled = true;
            updateProductionItemsTimer.AutoReset = true;
            updateProductionItemsTimer.Elapsed += new ElapsedEventHandler(OnUpdateProductionItems);


            //_updateTickThread = new Thread(updateTick);
            _updateTickThread = new System.Timers.Timer(1000);
            _updateTickThread.Enabled = true;
            _updateTickThread.AutoReset = true;
            _updateTickThread.Elapsed += new ElapsedEventHandler(updateTick);
            // _updateTickThread.Start();
            //updateProductionItemsTimer.Interval = 120000;//update every 2 minutes
            //updateProductionItemsTimer.Tick += new EventHandler(OnUpdateProductionItems);
            updateProductionItemsTimer.Start();
            //pushPendingOfflineTimer
            pushOfflinePendingTimer = new System.Timers.Timer(600000);//10 minutes
            pushOfflinePendingTimer.Enabled = true;
            pushOfflinePendingTimer.Elapsed += new ElapsedEventHandler(OnPendingOfflineTimer);
            //pushOfflinePendingTimer.Interval = 600000;//every 10 minutes
            //pushOfflinePendingTimer.Tick += new EventHandler(OnPendingOfflineTimer);
            pushOfflinePendingTimer.Start();


            var dateTo = DateTime.Now.AddDays(5).Date;
            var result = dateTo.Subtract(DateTime.Now.Date).TotalDays;
            Console.Write(result);
        }

        private void updateTick(object sender, ElapsedEventArgs args)
        {
            // while (true)
            // {
            _updateProductionItemsTickCounter++;
            lblSyncCounter.Invoke((MethodInvoker)(() => lblSyncCounter.Text = "Segundos para sincronizar " + _updateProductionItemsTickCounter + " de 120"));
            //Thread.Sleep(1000);
            //  }
        }

        private void scanThread()
        {
            while (true)
            {
                scan();
                Thread.Sleep(1);
            }
        }

        void initComponents()
        {
            listBoxLog = new ListBoxLog(listBox1);
            this.txtScaleWeight.BackColor = Color.White;
            this.WindowState = FormWindowState.Maximized;
            infrastructure = new InfrastructureWorker();
            container = new UnityContainer();
            container = infrastructure.RegisterDependencies(container);
            worker = new SMWorker(container.Resolve<IEFBaseUnitFactory>(),
                container.Resolve<IScaleProductListItemsRepository>(),
                container.Resolve<IScaleProductRepository>(),
                container.Resolve<IScaleRecordListItemsRepository>(),
                container.Resolve<IScaleRecordRepository>(),
                container.Resolve<IAllLineListItemsRepository>(),
                container.Resolve<IProductionScreenListItemsRepository>(),
                container.Resolve<ILineScalePortListItemsRepository>(),
                container.Resolve<ILineScalePortsRepository>(),
                container.Resolve<IParameterTypesRepository>(),
                container.Resolve<IReworkRepository>(),
                container.Resolve<IUserListItemsRepository>()
                );
            comboLines.DropDownStyle = ComboBoxStyle.DropDownList;
            pictureBox1.Image = Properties.Resources.mtd_logo;
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            isReworkCheckbox.Checked = false;
            comboReworkOptions.Visible = false;
            lblReworkMotive.Visible = false;
            GetProductionItems();
            GetScaleProducts();
            scaleSerialPort.PortName = "COM4";
            //clear and populate combo rework options
            comboReworkOptions.Items.Clear();
            foreach (var reworkOption in reworkOptions)
            {
                comboReworkOptions.Items.Add(reworkOption);
            }


            //System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
            //TwilioClient.ValidateSslCertificate();
            //TwilioClient.Init("ACe30e1f43744fd89ec9e50b6d9ec3e839", "e942dd189f589ef4fea1db01da1015eb");
            //var msg = MessageResource.Create(
            //    body: "hola",
            //    from: new Twilio.Types.PhoneNumber("+16505499288"),
            //    to: new Twilio.Types.PhoneNumber("+52" + "6312994367"));
            //Console.WriteLine("msg twilio: " + msg.Sid);
        }

        private void RegisterService()
        {
            RegistryKey reg = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\windows\\CurrentVersion\\Run", true);
            reg.SetValue("MTD Scales", Application.ExecutablePath.ToString());
        }

        private void UpdateData()
        {
            GetProductionItems();
            GetScaleProducts();
            getCOMPorts();
            scan();
        }

        private void Log(Level level, string msg)
        {
            listBoxLog.Log(level, msg);
        }

        private void setLog()
        {
            listBoxLog.Log(Level.Info, "test");
        }

        private void GetProductionItems()
        {
            // despues de las 11 tratar de no consultar la bd
            // if (DateTime.Now.Hour < 23)
            // {
            try
            {
                if (!isRework)// just query if not running on rework option
                {
                    Log(Level.Info, "Obteniendo datos de Produccion...");
                    var response = worker.CurrentProductionScreenLisItems();
                    if (response.Result == ApplicationServiceResult.Success)
                    {
                        todayProductionScreenItems = response.Payload.ToList();
                        Log(Level.Info, "Datos de Produccion obtenidos...");
                    }
                    else
                    {
                        Log(Level.Critical, "No se pudieron obtener datos de produccion... reiniciar el programa");
                        // displayMessage("No se pudieron obtener datos de produccion... reiniciar el programa");
                    }
                    // }
                    _isOffline = false;
                    txtOnline.Text = "En linea";
                    txtOnline.BackColor = Color.SteelBlue;
                }
            }
            catch (Exception)
            {
                _isOffline = true;
                txtOnline.Text = "Trabajando fuera de linea";
                txtOnline.BackColor = Color.Orange;
            }
        }

        private void GetScaleProducts()
        {
            var response = worker.GetScaleproducts();
            Log(Level.Info, "Obteniendo datos de los productos");
            if (response.Result == ApplicationServiceResult.Success)
            {
                scaleproducts = response.Payload.ToList();
                Log(Level.Info, "datos de los productos cargados");
            }
            else
            {
                //displayMessage("No se pudieron obtener los productos de la base de datos");
                Log(Level.Critical, "No se pudieron obtener los productos de la base de datos");
            }
        }

        public void KillThreads()
        {
            KillThreadWeight();
        }

        [SecurityPermissionAttribute(SecurityAction.Demand, ControlThread = true)]
        private void KillThreadWeight()
        {
            _updateWeightThread.Abort();
        }

        public void scan()
        {
            try
            {
                Log(Level.Info, "should scan");
                // first get COM ports to make sure port is not got disconnected...
                getCOMPorts();
                if (_canScanPort)
                {
                    if (!string.IsNullOrEmpty(portSelection))
                    {
                        scaleSerialPort.PortName = portSelection;
                        Log(Level.Info, "Reading COM Port");
                        readPortResponse = PortReaderWorker.ReadPort(scaleSerialPort);
                        if (readPortResponse.Result == ApplicationServiceResult.Success)
                        {
                            txtScaleWeight.Invoke((MethodInvoker)(() => txtScaleWeight.Text = readPortResponse.Payload));
                            // txtScaleWeight.Text = readPortResponse.Payload;
                            Log(Level.Info, "COM port read: " + readPortResponse.Payload);
                        }
                        else
                        {
                            // displayMessage(readPortResponse.Payload);
                            Log(Level.Error, readPortResponse.Payload);
                            txtScaleWeight.Invoke((MethodInvoker)(() => txtScaleWeight.Text = "0.0"));

                            Environment.Exit(0);
                            Application.Exit();

                            //txtScaleWeight.Text = "0.0";
                            //scaleSerialPort.Close();
                            //getCOMPorts();                           
                            //Task.Factory.StartNew(() =>
                            //{
                            // KillThreadWeight();
                            //});

                        }
                    }
                }
                else
                {
                    if (_cannotScanNotifiedFirstTime)
                    {
                        _cannotScanNotifiedFirstTime = false;
                        displayMessage("No se ha detectado la balanza... favor de conectarla e intentar de nuevo");
                        //  Environment.Exit(0);
                        // KillThreadWeight();
                        // Application.Exit();
                    }
                }
            }
            catch (Exception)
            {
                //displayMessage(ex.Message + " " + ex.InnerException);
                KillThreadWeight();
                // Application.ExitThread();
            }
        }

        //public void OnScaleTimer(object sender, EventArgs args)
        //{
        //    scan();
        //}

        public void OnTimer(object sender, ElapsedEventArgs args)
        {
            //not interrupt saving process or other main processes
            if (!isMainOperationWorking)
            {
                getCurrentProductionItem();
            }
        }

        public void OnPendingOfflineTimer(object sender, ElapsedEventArgs args)
        {
            // if (DateTime.Now.Hour < 23)
            // {
            pushPending();
            // }
        }

        public void OnUpdateProductionItems(object sender, ElapsedEventArgs args)
        {
            _updateProductionItemsTickCounter = 0;
            //TODO do not duplicate this code and put somewhere else to be shared with the serial number scan...
            if (isRework)
            {
                if (!(CurrentOTPIsValid()))
                {
                    isRework = false;
                    //tracking race condition 
                    if (_selectedScaleReworkOTPListItem != null)
                    {
                        if (worker.SetOTPExpired(_selectedScaleReworkOTPListItem.OTP).Result != ApplicationServiceResult.Success)
                        {
                            Trace.TraceInformation("Error while deactivating OTP Access: " + _selectedScaleReworkOTPListItem.OTP + " Timestamp: " + DateTime.Now);
                            Trace.Flush();
                        }
                    }
                    _selectedScaleReworkOTPListItem = null;
                    lblOTP.Invoke((MethodInvoker)(() =>
                    {
                        lblOTP.Text = "OTP: ";
                        lblOTP.Visible = false;
                        //just to double attempt to set it as false in the main ui thread
                        isRework = false;
                    }));
                    isReworkCheckbox.Invoke((MethodInvoker)(() => { isReworkCheckbox.Checked = false; }));
                    txtSerialNumber.Invoke((MethodInvoker)(() =>
                    {
                        txtSerialNumber.Text = "";
                        txtSerialNumber.Focus();
                    }));
                    txtCurrentItemModel.Invoke((MethodInvoker)(() => { txtCurrentItemModel.Text = "Linea no esta corriendo"; }));
                    txtCurrentUPC.Invoke((MethodInvoker)(() => { txtCurrentUPC.Text = ""; }));
                    txtSpecWeight1.Invoke((MethodInvoker)(() => txtSpecWeight1.Text = ""));
                    txtMinTolerance1.Invoke((MethodInvoker)(() => txtMinTolerance1.Text = "NA"));
                    txtMaxTolerance1.Invoke((MethodInvoker)(() => txtMaxTolerance1.Text = "NA"));
                    displayMessage("Acceso OTP Expirado, para continuar retrabajo ingrese nuevo token...");
                    return;
                }
            }
            GetProductionItems();
             getCurrentProductionItem();
        }

        private ApplicationServiceResponse loadData()
        {
            getCOMPorts();
            getProductionLines();
            return new ApplicationServiceResponse(ApplicationServiceResult.Success);
        }

        private void UPCFormClosed(object sender, FormClosedEventArgs e)
        {
            _requestingUPCFormVisible = false;
            GetProductionItems();
            GetScaleProducts();
            getCurrentProductionItem();
        }

        private void getCurrentProductionItem()
        {
            if (!isRework)
            {
                // if (DateTime.Now.Hour < 23)
                // {
                try
                {
                    Log(Level.Verbose, "Searching Current model for selected line");
                    if (selectedLine != null)
                    {
                        //get current model item
                        if (todayProductionScreenItems.Count > 0)
                        {
                            var todayModels = todayProductionScreenItems.Where(x => x.LineId == selectedLine.Id).ToList().OrderByDescending(x => x.Id).ToList().DistinctBy(x => x.ItemNumber).ToList();

                            if (todayModels.Count > 0)
                            {
                                listBoxSchedules.Invoke((MethodInvoker)(() => listBoxSchedules.Items.Clear()));
                                foreach (var todaySchedule in todayModels)
                                {
                                    listBoxSchedules.Invoke((MethodInvoker)(() => listBoxSchedules.Items.Add("" + todaySchedule.StartTime + "-" + todaySchedule.EndTime + " : " + todaySchedule.WorkOrder + " - " + todaySchedule.ItemNumber + " ")));
                                }
                                //set last HJ broadcast
                                var lastOrDefault = todayModels.FirstOrDefault();
                                if (lastOrDefault != null)
                                {
                                    if (!_isOffline)
                                    {
                                        lblLastBroadcast.Invoke((MethodInvoker)(() => lblLastBroadcast.Text = "Ultima transmision SB: " + lastOrDefault.UpdatedTimeStamp.Value));
                                        txtProduced.Invoke((MethodInvoker)(() => txtProduced.Text = "" + worker.CountTodayProducedForLineId(selectedLine.Id)));
                                        txtScanned.Invoke((MethodInvoker)(() => txtScanned.Text = "" + worker.CountTodayRecordsFromLineId(selectedLine.Id)));
                                    }
                                }
                                if (todayModels.Count == 1)
                                {
                                    lineProductionScreenListItems = new List<ProductionScreenListItem>();
                                    var currentModel = todayModels[0];
                                    lineProductionScreenListItems.Add(currentModel);
                                    //txtCurrentItemModel.Text = todayModels[0].ItemNumber;
                                    txtCurrentItemModel.Invoke((MethodInvoker)(()=>txtCurrentItemModel.Text = todayModels[0].ItemNumber));
                                    Log(Level.Verbose, "Item Number found:" + todayModels[0].ItemNumber);
                                    var resultCurrentItem = scaleproducts.Where(x => x.Name.Equals(currentModel.ItemNumber, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();
                                    if (resultCurrentItem != null)
                                    {
                                        txtCurrentUPC.Invoke((MethodInvoker)(() => txtCurrentUPC.Text = resultCurrentItem.Code));
                                        txtSpecWeight1.Invoke((MethodInvoker)(() => txtSpecWeight1.Text = resultCurrentItem.Weight.ToString()));
                                        txtSpecWeight1.Invoke((MethodInvoker)(() => txtSpecWeight1.BackColor = _backgroundWindowColor));
                                        txtMaxTolerance1.Invoke((MethodInvoker)(() => txtMaxTolerance1.Text = resultCurrentItem.MaxTolerance.ToString()));
                                        txtMaxTolerance1.Invoke((MethodInvoker)(() => txtMaxTolerance1.BackColor = _backgroundWindowColor));
                                        txtMaxTolerance1.Invoke((MethodInvoker)(() => txtMinTolerance1.Text = resultCurrentItem.MinTolerance.ToString()));
                                        txtMaxTolerance1.Invoke((MethodInvoker)(() => txtMinTolerance1.BackColor = _backgroundWindowColor));
                                    }
                                    else
                                    {
                                        //TODO add complexity to this scenario
                                        Log(Level.Critical, "No se encontro UPC del modelo actual");
                                        txtCurrentUPC.Invoke((MethodInvoker)(() => txtCurrentUPC.Text = "No se encontro UPC del modelo actual"));
                                        txtMaxTolerance1.Invoke((MethodInvoker)(() => txtMaxTolerance1.Text = "NA"));
                                        txtMaxTolerance1.Invoke((MethodInvoker)(() => txtMaxTolerance1.BackColor = Color.Red));
                                        txtMinTolerance1.Invoke((MethodInvoker)(() => txtMinTolerance1.Text = "NA"));
                                        txtMinTolerance1.Invoke((MethodInvoker)(() => txtMinTolerance1.BackColor = Color.Red));
                                        txtSpecWeight1.Invoke((MethodInvoker)(() => txtSpecWeight1.Text = "NA"));
                                        txtSpecWeight1.Invoke((MethodInvoker)(() => txtSpecWeight1.BackColor = Color.Red));
                                        if (!string.IsNullOrEmpty(currentModel.ItemNumber))
                                        {
                                            //05/28/2021 if is rework then not to ask for UPC since we are going to grab ir from rework OTP itself
                                            if (!isRework)
                                            {
                                                RequestUPCForm(currentModel.ItemNumber);
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    if (todayModels.Count >= 2)
                                    {
                                        lineProductionScreenListItems = new List<ProductionScreenListItem>();
                                        var currentModelPrimary = todayModels[0];
                                        var currentModelSecondary = todayModels[1];
                                        lineProductionScreenListItems.Add(currentModelPrimary);
                                        lineProductionScreenListItems.Add(currentModelSecondary);
                                        var resultCurrentItemPrimary = scaleproducts.Where(x => x.Name.Equals(currentModelPrimary.ItemNumber, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();
                                        var resultCurrentItemSecondary = scaleproducts.Where(x => x.Name.Equals(currentModelSecondary.ItemNumber, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();
                                        if (resultCurrentItemPrimary != null && resultCurrentItemSecondary != null)
                                        {
                                            txtCurrentUPC.Invoke((MethodInvoker)(() => txtCurrentUPC.Text = resultCurrentItemPrimary.Code + " / " + resultCurrentItemSecondary.Code));
                                            txtCurrentItemModel.Invoke((MethodInvoker)(() => txtCurrentItemModel.Text = currentModelPrimary.ItemNumber + " / " + currentModelSecondary.ItemNumber));
                                            txtSpecWeight1.Invoke((MethodInvoker)(() => txtSpecWeight1.Text = resultCurrentItemPrimary.Weight.ToString()));
                                            txtMaxTolerance1.Invoke((MethodInvoker)(() => txtMaxTolerance1.Text = resultCurrentItemPrimary.MaxTolerance.ToString()));
                                            txtMinTolerance1.Invoke((MethodInvoker)(() => txtMinTolerance1.Text = resultCurrentItemPrimary.MinTolerance.ToString()));
                                            txtSpecWeight2.Invoke((MethodInvoker)(() => txtSpecWeight2.Text = resultCurrentItemSecondary.Weight.ToString()));
                                            txtMinTolerance2.Invoke((MethodInvoker)(() => txtMaxTolerance2.Text = resultCurrentItemSecondary.MaxTolerance.ToString()));
                                            txtMinTolerance2.Invoke((MethodInvoker)(() => txtMinTolerance2.Text = resultCurrentItemSecondary.MinTolerance.ToString()));
                                        }
                                        else
                                        {

                                            if (resultCurrentItemPrimary == null) //request UPC Primary
                                            {
                                                Log(Level.Critical, "No se encontro UPC del modelo actual");
                                                txtCurrentUPC.Invoke((MethodInvoker)(() => txtCurrentUPC.Text = "No se encontro UPC del modelo actual"));
                                                txtMaxTolerance1.Invoke((MethodInvoker)(() => txtMaxTolerance1.Text = "NA"));
                                                txtMaxTolerance1.Invoke((MethodInvoker)(() => txtMaxTolerance1.BackColor = Color.Red));
                                                txtMinTolerance1.Invoke((MethodInvoker)(() => txtMinTolerance1.Text = "NA"));
                                                txtMinTolerance1.Invoke((MethodInvoker)(() => txtMinTolerance1.BackColor = Color.Red));
                                                txtSpecWeight1.Invoke((MethodInvoker)(() => txtSpecWeight1.Text = "NA"));
                                                txtSpecWeight1.Invoke((MethodInvoker)(() => txtSpecWeight1.BackColor = Color.Red));
                                                if (!string.IsNullOrEmpty(currentModelPrimary.ItemNumber))
                                                {
                                                    RequestUPCForm(currentModelPrimary.ItemNumber);
                                                }
                                            }
                                            else
                                            { //request UPC Secondary
                                                Log(Level.Critical, "No se encontro UPC del modelo actual");
                                                txtCurrentUPC.Invoke((MethodInvoker)(() => txtCurrentUPC.Text = "No se encontro UPC del modelo actual"));
                                                txtMaxTolerance2.Invoke((MethodInvoker)(() => txtMaxTolerance2.Text = "NA"));
                                                txtMaxTolerance2.Invoke((MethodInvoker)(() => txtMaxTolerance2.BackColor = Color.Red));
                                                txtMinTolerance2.Invoke((MethodInvoker)(() => txtMinTolerance2.Text = "NA"));
                                                txtMinTolerance2.Invoke((MethodInvoker)(() => txtMinTolerance2.BackColor = Color.Red));
                                                txtSpecWeight2.Invoke((MethodInvoker)(() => txtSpecWeight2.Text = "NA"));
                                                txtSpecWeight2.Invoke((MethodInvoker)(() => txtSpecWeight2.BackColor = Color.Red));
                                                if (!string.IsNullOrEmpty(currentModelSecondary.ItemNumber))
                                                {
                                                    RequestUPCForm(currentModelSecondary.ItemNumber);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            //TODO validate save data multiple models 
                            else//line not running
                            {
                                if (!isRework)
                                {
                                    txtCurrentItemModel.Invoke((MethodInvoker)(() => txtCurrentItemModel.Text = "Linea no esta corriendo"));
                                    txtMaxTolerance1.Invoke((MethodInvoker)(() => txtMaxTolerance1.Text = "NA"));
                                    txtMinTolerance1.Invoke((MethodInvoker)(() => txtMinTolerance1.Text = "NA"));
                                    txtCurrentUPC.Invoke((MethodInvoker)(() => txtCurrentUPC.Text = ""));
                                    txtMaxTolerance2.Invoke((MethodInvoker)(() => txtMaxTolerance2.Text = "NA"));
                                    txtMinTolerance2.Invoke((MethodInvoker)(() => txtMinTolerance2.Text = "NA"));
                                    txtSpecWeight1.Invoke((MethodInvoker)(() => txtSpecWeight1.Text = ""));
                                    txtProduced.Invoke((MethodInvoker)(() => { txtProduced.Text = ""; }));
                                    txtScanned.Invoke((MethodInvoker)(() => { txtScanned.Text = ""; }));
                                }
                            }
                        }
                        else
                        {
                            Log(Level.Critical, "No se encontraron datos de produccion");
                        }
                    }
                    ///commented since in order to update items, eat this quietly and do from another pipeline filter
                    else
                    {
                        Log(Level.Critical, "Modelo Actual: Debe Seleccionar la linea primero...");
                    }
                    //else
                    //{
                    //    displayMessage("Modelo Actual: Debe Seleccionar la linea primero...");
                    //}
                }
                catch (Exception ex)
                {
                    Log(Level.Error, ex.Message);
                    return;
                }
                //}///end if, //TODO: remove and apply a complex process to this...
            }
        }

        private void getCOMPorts()
        {
            try
            {
                ManagementObjectSearcher searcher = new ManagementObjectSearcher("root\\cimv2",
                    "SELECT * FROM Win32_PnPEntity WHERE ClassGuid=\"{4d36e978-e325-11ce-bfc1-08002be10318}\"");

                foreach (ManagementObject queryObj in searcher.Get())
                {

                    var qObject = string.Format("{0}", queryObj["Name"]);
                    Log(Level.Error, qObject);
                    if (qObject.Contains("Prolific USB-to-Serial Comm Port"))
                    {
                        if (qObject.Contains("(COM"))
                        {
                            int indexOfCOM = qObject.IndexOf("(COM");
                            lblDriver.Text = qObject.ToString();
                            portSelection = qObject.Substring(indexOfCOM + 1, qObject.Length - indexOfCOM - 2);
                            lblLineCurrentPort.Text = "Puerto Detectado: " + portSelection.ToString();
                            Log(Level.Verbose, "Detected COM Port: " + portSelection.ToString());
                        }
                        _canScanPort = true;
                        Log(Level.Verbose, "scale device found can scan serial port");
                        break;
                    }
                }
                if (!_canScanPort)
                {
                    Log(Level.Critical, "Can not scan Serial Port scale device not found...");
                    lblDriver.Text = String.Empty;
                    lblLineCurrentPort.Text = "No se detecto Puerto para scanear...";
                }
            }
            catch (ManagementException e)
            {
                //displayMessage(e.Message + " " + e.InnerException);
                Log(Level.Critical, "An error occurred while querying for WMI data: " + e.Message);
            }
        }
        /// <summary>
        /// gets lines and populates dropdown
        /// </summary>
        private void getProductionLines()
        {
            try
            {
                Log(Level.Info, "Updating Production Lines");
                var linesResponse = worker.GetAllLineListItems();
                if (linesResponse.Result == ApplicationServiceResult.Success)
                {
                    availableLines = linesResponse.Payload.ToList();
                    foreach (var line in availableLines)
                    {
                        comboLines.Items.Add(line.Alias);
                    }
                    Log(Level.Info, "Lines updated...");
                }
                else
                {
                    Log(Level.Critical, "Error while trying to get production lines info");
                    // displayMessage("Error ocurrido al obtener las lineas");
                }
            }
            catch (Exception ex)
            {
                displayMessage("get lines" + ex.Message + " " + ex.InnerException);
            }
        }

        private void displayMessage(string msg)
        {
            MessageBox.Show(msg, "Falla en el Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void RequestUPCForm(string itemNumber)
        {
            if (!_requestingUPCFormVisible)
            {
                AddUPCForm aup = new AddUPCForm(itemNumber, worker);
                aup.FormClosed += new FormClosedEventHandler(UPCFormClosed);
                _requestingUPCFormVisible = true;
                aup.Show();
            }
        }

        private void SendCART(string itemNumber, string serialNumber, string difference, string weight, bool isUnder, bool isOver, int lineId)
        {
            try
            {
                if (worker.CARTScaleMachinesIsEnabled().Payload)
                {
                    string url = String.Empty;
                    if (isOver)
                    {
                        url = "http://ngcoreplatform.azurewebsites.net/api/SCartQ2FyZEV4dGVybmFsTW9iaWxl?IssueTypeId=3034&OwnerId=1&CardTypeId=2&LineId=" + lineId + "&Notes=" + "Scale%20weight%20Item%20Number%20" + itemNumber + "%20Serial%20" + serialNumber + "%20did%20not%20passed%20spec:%20weight:%20" + weight + " %20overweight%20difference:%20" + difference;
                    }
                    if (isUnder)
                    {
                        url = "http://ngcoreplatform.azurewebsites.net/api/SCartQ2FyZEV4dGVybmFsTW9iaWxl?IssueTypeId=3034&OwnerId=1&CardTypeId=2&LineId=" + lineId + "&Notes=" + "Scale%20weight%20Item%20Number%20" + itemNumber + "%20Serial%20" + serialNumber + "%20did%20not%20passed%20spec:%20weight:%20" + weight + " %20underweight%20difference:%20" + difference;
                    }

                    HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                    using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                    {
                        using (Stream stream = response.GetResponseStream())
                        {
                            using (StreamReader reader = new StreamReader(stream))
                            {
                                Log(Level.Verbose, "CART Notification sent...");
                                Console.WriteLine(reader.ReadToEnd());
                                Console.WriteLine("result");
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                Log(Level.Error, "Error while sending CART");
            }
        }


        private void txtSerialNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            // validate fields, weights and save information
            // press enter and validate 
            if (e.KeyChar == (char)13)
            {
                var scannedSerial = txtSerialNumber.Text;
                if (string.IsNullOrEmpty(scannedSerial))
                {
                    displayMessage("La serie no puede estar vacia, escanear de nuevo....");
                    txtSerialNumber.Text = String.Empty;
                    txtSerialNumber.Focus();
                    return;
                }
                if (scannedSerial.StartsWith("P") || scannedSerial.StartsWith("p"))
                {
                    displayMessage("Se esta escaneando el Numero de Parte en el campo del Numero de Serie, escanear de nuevo....");
                    txtSerialNumber.Text = String.Empty;
                    txtPartNumber.Text = String.Empty;
                    txtPartNumber.Focus();
                    return;
                }
                if (isRework)
                {
                    if (!(CurrentOTPIsValid()))
                    {
                        isRework = false;
                        if (worker.SetOTPExpired(_selectedScaleReworkOTPListItem.OTP).Result != ApplicationServiceResult.Success)
                        {
                            Trace.TraceInformation("Error while deactivating OTP Access: " + _selectedScaleReworkOTPListItem.OTP + " Timestamp: " + DateTime.Now);
                            Trace.Flush();
                        }
                        _selectedScaleReworkOTPListItem = null;
                        lblOTP.Invoke((MethodInvoker)(() =>
                        {
                            lblOTP.Text = "OTP: ";
                            lblOTP.Visible = false;
                        }));
                        isReworkCheckbox.Checked = false;
                        txtSerialNumber.Invoke((MethodInvoker)(() =>
                        {
                            txtSerialNumber.Text = "";
                            txtSerialNumber.Focus();
                        }));
                        txtCurrentItemModel.Invoke((MethodInvoker)(() => { txtCurrentItemModel.Text = "Linea no esta corriendo"; }));
                        txtCurrentUPC.Invoke((MethodInvoker)(() => { txtCurrentUPC.Text = ""; }));
                        txtSpecWeight1.Invoke((MethodInvoker)(() => txtSpecWeight1.Text = ""));
                        txtMinTolerance1.Invoke((MethodInvoker)(() => txtMinTolerance1.Text = "NA"));
                        txtMaxTolerance1.Invoke((MethodInvoker)(() => txtMaxTolerance1.Text = "NA"));
                        displayMessage("Acceso OTP Expirado, para continuar retrabajo ingrese nuevo token...");
                        return;
                    }
                    //05.24.2021 we've updated rework terms by using OTPS
                    //try
                    //{
                    //    var item = comboReworkOptions.SelectedIndex;
                    //    if (item < 0)
                    //    {
                    //        displayMessage("debe seleccionar el motivo del retrabajo");
                    //        return;
                    //    }
                    //}
                    //catch (Exception)
                    //{
                    //    displayMessage("debe seleccionar el motivo del retrabajo");
                    //}
                }

                isMainOperationWorking = true;
                getCurrentProductionItem();
                //updateScreenWeight.Stop();
                if (selectedLine != null)
                {
                    if (!string.IsNullOrEmpty(txtPartNumber.Text.ToString()))
                    {
                        var enteredPartNumber = txtPartNumber.Text;
                        if (enteredPartNumber.StartsWith("P", StringComparison.InvariantCultureIgnoreCase))
                        {
                            enteredPartNumber = enteredPartNumber.Substring(1, enteredPartNumber.Length - 1);
                        }
                        if (!string.IsNullOrEmpty(txtSerialNumber.Text.ToString()))
                        {
                            if (isRework)
                            {
                                if (!enteredPartNumber.Equals(_selectedScaleReworkOTPListItem.ItemNumber, StringComparison.InvariantCultureIgnoreCase))
                                {
                                    displayMessage("El numero de parte escaneado no coincide con el numero de parte de retrabajo OTP");
                                    txtSerialNumber.Text = String.Empty;
                                    txtPartNumber.Text = String.Empty;
                                    txtPartNumber.Focus();
                                    return;
                                }
                                //05/24/2021 updating rwk 
                                bool isOverWeight = false;
                                bool isUnderWeight = false;
                                bool isValidToSpec = false;
                                double difference = 0.0;
                                double weight = safeDoubleValue(txtScaleWeight.Text);
                                //change rework specs to current scale product query per production changes 
                                var sproduct = scaleproducts.Where(x => x.Name.Equals(enteredPartNumber, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();
                                if (sproduct == null)
                                {
                                    Log(Level.Critical, "Error: scale product not found, no specs available");
                                    displayMessage("No se encontro especificaciones del numero de parte en los productos de la bascula...");
                                }
                                else
                                {
                                    double expectedWeight = sproduct.Weight;
                                    txtSpecWeight1.Invoke((MethodInvoker)(() => txtSpecWeight1.Text = "" + expectedWeight));
                                    //set txts on screen
                                    double minSpec = sproduct.MinTolerance;
                                    txtMinTolerance1.Invoke((MethodInvoker)(() => txtMinTolerance1.Text = "" + minSpec));
                                    double maxSpec = sproduct.MaxTolerance;
                                    txtMaxTolerance1.Invoke((MethodInvoker)(() => txtMaxTolerance1.Text = "" + maxSpec));
                                    double minTotal = sproduct.Weight - sproduct.MinTolerance;
                                    double maxTotal = sproduct.Weight + sproduct.MaxTolerance;
                                    var note = String.Empty;
                                    if (minSpec > 0 && maxSpec > 0)
                                    {
                                        minTotal = expectedWeight - minSpec; //minSpec
                                        maxTotal = expectedWeight + maxSpec;//maxSpec
                                        if (weight >= minTotal && weight <= maxTotal)
                                        {
                                            isValidToSpec = true;
                                            isUnderWeight = false;
                                            isOverWeight = false;
                                            txtResult.BackColor = Color.Green;
                                            difference = weight - minTotal;
                                        }
                                        else
                                        {
                                            if (failedRecords == null) failedRecords = new List<ScaleRecord>();
                                            if (weight < minTotal)
                                            {
                                                isValidToSpec = false;
                                                isUnderWeight = true;
                                                isOverWeight = false;
                                                difference = weight - minTotal;
                                                txtResult.BackColor = Color.Red;
                                            }
                                            else
                                            {
                                                if (weight > maxTotal)
                                                {
                                                    isValidToSpec = false;
                                                    isUnderWeight = false;
                                                    isOverWeight = true;
                                                    difference = weight - maxTotal;
                                                    txtResult.BackColor = Color.Red;
                                                }
                                            }
                                        }
                                    }
                                    //save
                                    if (!isValidToSpec)
                                    {
                                        //put the note here...
                                        ReworkOptionsForm reworkOptionsForm = new ReworkOptionsForm();
                                        if (reworkOptionsForm.ShowDialog() == DialogResult.OK)
                                        {
                                            note = reworkOptionsForm.ReturnValue;
                                        }
                                    }
                                    var reworkType = String.Empty;
                                    if (isRework)
                                    {
                                        try
                                        {
                                            //reworkType = comboReworkOptions.SelectedItem.ToString();
                                            reworkType = _selectedScaleReworkOTPListItem.ReworkType;
                                        }
                                        catch (Exception)
                                        {
                                            reworkType = String.Empty;
                                        }
                                    }
                                    var recordFoundResponse = worker.RetrieveBySerialNumberAndPartNumber(txtSerialNumber.Text, enteredPartNumber);

                                    var recordFound = recordFoundResponse.Payload;
                                    if (recordFound != null)
                                    {

                                        ScaleRecord record = new ScaleRecord()
                                        {
                                            Timestamp = DateTime.Now,
                                            CurrentUPC = recordFound.CurrentUPC,
                                            IsOverWeight = isOverWeight,
                                            IsUnderWeight = isUnderWeight,
                                            IsValidToSpec = isValidToSpec,
                                            LineId = selectedLine.Id,
                                            SerialNumber = txtSerialNumber.Text,
                                            ExpectedWeight = expectedWeight,
                                            ScaleWeight = weight,
                                            WeightDifference = difference,
                                            IsRework = isRework,
                                            Note = note,
                                            PartNumber = enteredPartNumber,
                                            MaxToleranceSpec = maxSpec,
                                            MinToleranceSpec = minSpec,
                                            MaxToleranceTotal = maxTotal,
                                            MinToleranceTotal = minTotal,
                                            Schedule = recordFound.Schedule,
                                            ReworkType = reworkType,
                                            IsUnrecognizedItem = false
                                        };
                                        var saveRecordResponse = worker.ScaleRecord(record, OperationOption.create);
                                        if (saveRecordResponse.Result == ApplicationServiceResult.Success)
                                        {
                                            Log(Level.Info, "Record was successfully saved");
                                        }
                                        else
                                        {
                                            Log(Level.Info, "Error while trying to save scale record...");
                                        }
                                        ////repeat
                                        ScaleRework scaleRwk = new ScaleRework()
                                       {
                                           CurrentUPC = sproduct.Code,
                                           ExpectedWeight = sproduct.Weight,
                                           IsOverWeight = isOverWeight,
                                           IsRework = true,
                                           IsUnderWeight = isUnderWeight,
                                           IsValidToSpec = isValidToSpec,
                                           LineId = selectedLine.Id,
                                           MaxToleranceSpec = maxSpec,
                                           MaxToleranceTotal = maxTotal,
                                           MinToleranceSpec = minSpec,
                                           MinToleranceTotal = minTotal,
                                           Note = note,
                                           PartNumber = enteredPartNumber,
                                           ReworkId = _selectedScaleReworkOTPListItem.ReworkId,
                                           ReworkIdentifier = String.Empty,
                                           ReworkType = _selectedScaleReworkOTPListItem.ReworkType,
                                           ScaleWeight = weight,
                                           SerialNumber = txtSerialNumber.Text,
                                           Timestamp = DateTime.Now,
                                           WeightDifference = difference
                                       };
                                        ///
                                        if (!scaleRwk.IsValidToSpec)
                                        {
                                            badCounter++;
                                            txtBadCounter.Invoke((MethodInvoker)(() => { txtBadCounter.Text = "" + badCounter; }));
                                            //send CART 
                                            Task.Factory.StartNew(() =>
                                            {
                                                if (!string.IsNullOrEmpty(txtSerialNumber.Text.ToString()))
                                                {
                                                    SendCART(txtCurrentItemModel.Text.ToString(), txtSerialNumber.Text.ToString(), difference.ToString(), weight.ToString(), isUnderWeight, isOverWeight, selectedLine.Id);
                                                }
                                            });

                                            //failedRecords.Add(record);
                                            //if (failedRecords.Count >= 5)
                                            //{
                                            //    //send email or block app 
                                            //}
                                        }
                                        else
                                        {
                                            goodCounter++;
                                            txtGoodCounter.Invoke((MethodInvoker)(() => { txtGoodCounter.Text = "" + goodCounter; }));
                                        }
                                        ///
                                        var saveRwkResponse = worker.CreateScaleRework(scaleRwk);
                                        if (saveRwkResponse.Result == ApplicationServiceResult.Success)
                                        {
                                            Log(Level.Info, "Scale Rework Item was successfully saved.");
                                        }
                                        else
                                        {
                                            Trace.TraceWarning("Error while trying to save scale rework item...");
                                            Trace.Flush();
                                            Log(Level.Info, "Error while trying to save scale rework item...");
                                        }
                                        //repeat save if i found item
                                    }
                                    else
                                    {
                                        //TODO record not found and rework is selected
                                        // displayMessage("No existe historico de este numero de parte en retrabajo");
                                        ScaleRecord record = new ScaleRecord()
                                        {
                                            Timestamp = DateTime.Now,
                                            CurrentUPC = sproduct.Code,
                                            IsOverWeight = isOverWeight,
                                            IsUnderWeight = isUnderWeight,
                                            IsValidToSpec = isValidToSpec,
                                            LineId = selectedLine.Id,
                                            SerialNumber = txtSerialNumber.Text,
                                            ExpectedWeight = sproduct.Weight,
                                            ScaleWeight = weight,
                                            WeightDifference = difference,
                                            IsRework = isRework,
                                            Note = note,
                                            PartNumber = enteredPartNumber,
                                            MaxToleranceSpec = maxSpec,
                                            MinToleranceSpec = minSpec,
                                            MaxToleranceTotal = maxTotal,
                                            MinToleranceTotal = minTotal,
                                            Schedule = "Not Available",
                                            ReworkType = reworkType,
                                            IsUnrecognizedItem = true
                                        };
                                        var saveRecordResponse = worker.ScaleRecord(record, OperationOption.create);
                                        if (saveRecordResponse.Result == ApplicationServiceResult.Success)
                                        {
                                            Log(Level.Info, "Record was successfully saved");
                                        }
                                        else
                                        {
                                            Log(Level.Info, "Error while trying to save scale record...");
                                        }

                                        ScaleRework scaleRwk = new ScaleRework()
                                        {
                                            CurrentUPC = sproduct.Code,
                                            ExpectedWeight = sproduct.Weight,
                                            IsOverWeight = isOverWeight,
                                            IsRework = true,
                                            IsUnderWeight = isUnderWeight,
                                            IsValidToSpec = isValidToSpec,
                                            LineId = selectedLine.Id,
                                            MaxToleranceSpec = maxSpec,
                                            MaxToleranceTotal = maxTotal,
                                            MinToleranceSpec = minSpec,
                                            MinToleranceTotal = minTotal,
                                            Note = note,
                                            PartNumber = enteredPartNumber,
                                            ReworkId = _selectedScaleReworkOTPListItem.ReworkId,
                                            ReworkIdentifier = String.Empty,
                                            ReworkType = _selectedScaleReworkOTPListItem.ReworkType,
                                            ScaleWeight = weight,
                                            SerialNumber = txtSerialNumber.Text,
                                            Timestamp = DateTime.Now,
                                            WeightDifference = difference
                                        };
                                        ///
                                        if (!scaleRwk.IsValidToSpec)
                                        {
                                            badCounter++;
                                            txtBadCounter.Invoke((MethodInvoker)(() => { txtBadCounter.Text = "" + badCounter; }));
                                            //send CART 
                                            Task.Factory.StartNew(() =>
                                            {
                                                if (!string.IsNullOrEmpty(txtSerialNumber.Text.ToString()))
                                                {
                                                    SendCART(txtCurrentItemModel.Text.ToString(), txtSerialNumber.Text.ToString(), difference.ToString(), weight.ToString(), isUnderWeight, isOverWeight, selectedLine.Id);
                                                }
                                            });

                                            //failedRecords.Add(record);
                                            //if (failedRecords.Count >= 5)
                                            //{
                                            //    //send email or block app 
                                            //}
                                        }
                                        else
                                        {
                                            goodCounter++;
                                            txtGoodCounter.Invoke((MethodInvoker)(() => { txtGoodCounter.Text = "" + goodCounter; }));
                                        }
                                        ///
                                        var saveRwkResponse = worker.CreateScaleRework(scaleRwk);
                                        if (saveRwkResponse.Result == ApplicationServiceResult.Success)
                                        {
                                            Log(Level.Info, "Scale Rework Item was successfully saved.");
                                        }
                                        else
                                        {
                                            Trace.TraceWarning("Error while trying to save scale rework item...");
                                            Trace.Flush();
                                            Log(Level.Info, "Error while trying to save scale rework item...");
                                        }
                                    }
                                }
                                ///end of updating rwk 05/24/2021                               
                            } //NOT REWORK BELOW
                            else
                            {
                                if (txtScaleWeight.Text.Length > 0)
                                {
                                    bool isOverWeight = false;
                                    bool isUnderWeight = false;
                                    bool isValidToSpec = false;
                                    double difference = 0.0;
                                    double weight = safeDoubleValue(txtScaleWeight.Text);
                                    double expectedWeight = 0.0;
                                    double minSpec = 0.0;
                                    double maxSpec = 0.0;
                                    double minTotal = 0.0;
                                    double maxTotal = 0.0;
                                    var schedule = String.Empty;
                                    // compare multiple records

                                    if (lineProductionScreenListItems.Count > 0)
                                    {
                                        #region single item
                                        if (lineProductionScreenListItems.Count == 1)
                                        {
                                            if (lineProductionScreenListItems[0].ItemNumber.Equals(enteredPartNumber, StringComparison.InvariantCultureIgnoreCase))
                                            {
                                                expectedWeight = safeDoubleValue(txtSpecWeight1.Text);
                                                minSpec = safeDoubleValue(txtMinTolerance1.Text);
                                                maxSpec = safeDoubleValue(txtMaxTolerance1.Text);
                                                schedule = lineProductionScreenListItems[0].WorkOrder.ToString();
                                                if (minSpec > 0 && maxSpec > 0)
                                                {
                                                    minTotal = expectedWeight - minSpec; //minSpec
                                                    maxTotal = expectedWeight + maxSpec;//maxSpec
                                                    if (weight >= minTotal && weight <= maxTotal)
                                                    {
                                                        isValidToSpec = true;
                                                        isUnderWeight = false;
                                                        isOverWeight = false;
                                                        txtResult.BackColor = Color.Green;
                                                        difference = weight - minTotal;
                                                    }
                                                    else
                                                    {
                                                        if (failedRecords == null) failedRecords = new List<ScaleRecord>();
                                                        if (weight < minTotal)
                                                        {
                                                            isValidToSpec = false;
                                                            isUnderWeight = true;
                                                            isOverWeight = false;
                                                            difference = weight - minTotal;
                                                            txtResult.BackColor = Color.Red;
                                                        }
                                                        else
                                                        {
                                                            if (weight > maxTotal)
                                                            {
                                                                isValidToSpec = false;
                                                                isUnderWeight = false;
                                                                isOverWeight = true;
                                                                difference = weight - maxTotal;
                                                                txtResult.BackColor = Color.Red;
                                                            }
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    //If min or max are -1 then request UPC info since its not set it up
                                                    RequestUPCForm(txtCurrentItemModel.Text.ToString());
                                                }
                                            }
                                            else
                                            {
                                                displayMessage("Numero de Parte escaneado no coincide, escanear de nuevo");
                                                txtPartNumber.Text = String.Empty;
                                                txtSerialNumber.Text = String.Empty;
                                                txtPartNumber.Focus();
                                            }
                                        }
                                        #endregion
                                        else
                                        {
                                            #region multiple items
                                            if (lineProductionScreenListItems.Count == 2)
                                            {
                                                double max = safeDoubleValue(txtMaxTolerance1.Text);
                                                double min = safeDoubleValue(txtMinTolerance1.Text);
                                                double max2 = safeDoubleValue(txtMaxTolerance2.Text);
                                                double min2 = safeDoubleValue(txtMinTolerance2.Text);
                                                // verify if matches first item
                                                if (lineProductionScreenListItems[0].ItemNumber.Equals(enteredPartNumber, StringComparison.InvariantCultureIgnoreCase))
                                                {
                                                    minSpec = min;
                                                    maxSpec = max;
                                                    if (min > 0 && max > 0)
                                                    {
                                                        expectedWeight = safeDoubleValue(txtSpecWeight1.Text);
                                                        minTotal = expectedWeight - min;
                                                        maxTotal = expectedWeight + max;
                                                        schedule = lineProductionScreenListItems[0].WorkOrder.ToString();
                                                        //maxTotal = safeDoubleValue(txtSpecWeight1.Text) + max;
                                                        if (weight >= minTotal && weight <= maxTotal)
                                                        {
                                                            isValidToSpec = true;
                                                            isUnderWeight = false;
                                                            isOverWeight = false;
                                                            txtResult.BackColor = Color.Green;
                                                            difference = weight - minTotal;
                                                        }
                                                        else
                                                        {
                                                            if (failedRecords == null) failedRecords = new List<ScaleRecord>();
                                                            if (weight < minTotal)
                                                            {
                                                                isValidToSpec = false;
                                                                isUnderWeight = true;
                                                                isOverWeight = false;
                                                                difference = weight - minTotal;
                                                                txtResult.BackColor = Color.Red;
                                                            }
                                                            else
                                                            {
                                                                if (weight > maxTotal)
                                                                {
                                                                    isValidToSpec = false;
                                                                    isUnderWeight = false;
                                                                    isOverWeight = true;
                                                                    difference = weight - maxTotal;
                                                                    txtResult.BackColor = Color.Red;
                                                                }
                                                            }
                                                        }
                                                    }
                                                    else
                                                    {
                                                        //If min or max are -1 then request UPC info since its not set it up
                                                        RequestUPCForm(txtCurrentItemModel.Text.ToString());
                                                    }
                                                }
                                                else
                                                {
                                                    //verify if matches second item
                                                    if (lineProductionScreenListItems[1].ItemNumber.Equals(enteredPartNumber, StringComparison.InvariantCultureIgnoreCase))
                                                    {
                                                        if (min2 > 0 && max2 > 0)
                                                        {
                                                            minSpec = min2;
                                                            maxSpec = max2;
                                                            expectedWeight = safeDoubleValue(txtSpecWeight2.Text);
                                                            minTotal = safeDoubleValue(txtSpecWeight2.Text) - min2;
                                                            maxTotal = safeDoubleValue(txtSpecWeight2.Text) + max2;
                                                            schedule = lineProductionScreenListItems[1].WorkOrder.ToString();
                                                            if (weight >= minTotal && weight <= maxTotal)
                                                            {
                                                                isValidToSpec = true;
                                                                isUnderWeight = false;
                                                                isOverWeight = false;
                                                                txtResult.BackColor = Color.Green;
                                                                difference = weight - minTotal;
                                                            }
                                                            else
                                                            {
                                                                if (failedRecords == null) failedRecords = new List<ScaleRecord>();
                                                                if (weight < minTotal)
                                                                {
                                                                    isValidToSpec = false;
                                                                    isUnderWeight = true;
                                                                    isOverWeight = false;
                                                                    difference = weight - minTotal;
                                                                    txtResult.BackColor = Color.Red;
                                                                }
                                                                else
                                                                {
                                                                    if (weight > maxTotal)
                                                                    {
                                                                        isValidToSpec = false;
                                                                        isUnderWeight = false;
                                                                        isOverWeight = true;
                                                                        difference = weight - maxTotal;
                                                                        txtResult.BackColor = Color.Red;
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                    else
                                                    {
                                                        displayMessage("Numero de Parte escaneado no coincide");
                                                        txtPartNumber.Text = String.Empty;
                                                        txtSerialNumber.Text = String.Empty;
                                                        txtPartNumber.Focus();
                                                    }
                                                }
                                            }
                                            #endregion
                                        }
                                    }

                                    var note = String.Empty;
                                    // if (isRework)
                                    if (!isValidToSpec)
                                    {
                                        //put the note here...
                                        ReworkOptionsForm reworkOptionsForm = new ReworkOptionsForm();
                                        if (reworkOptionsForm.ShowDialog() == DialogResult.OK)
                                        {
                                            note = reworkOptionsForm.ReturnValue;
                                        }
                                    }
                                    var reworkType = String.Empty;
                                    if (isRework)
                                    {
                                        try
                                        {
                                            reworkType = comboReworkOptions.SelectedItem.ToString();
                                        }
                                        catch (Exception)
                                        {
                                            reworkType = String.Empty;
                                        }
                                    }
                                    ScaleRecord record = new ScaleRecord()
                                    {
                                        Timestamp = DateTime.Now,
                                        CurrentUPC = txtCurrentUPC.Text,
                                        IsOverWeight = isOverWeight,
                                        IsUnderWeight = isUnderWeight,
                                        IsValidToSpec = isValidToSpec,
                                        LineId = selectedLine.Id,
                                        SerialNumber = txtSerialNumber.Text,
                                        ExpectedWeight = expectedWeight,
                                        ScaleWeight = weight,
                                        WeightDifference = difference,
                                        IsRework = isRework,
                                        Note = note,
                                        PartNumber = enteredPartNumber,
                                        MaxToleranceSpec = maxSpec,
                                        MinToleranceSpec = minSpec,
                                        MaxToleranceTotal = maxTotal,
                                        MinToleranceTotal = minTotal,
                                        Schedule = schedule,
                                        ReworkType = reworkType,
                                        IsUnrecognizedItem = false
                                    };
                                    if (!record.IsValidToSpec)
                                    {
                                        badCounter++;
                                        txtBadCounter.Text = "" + badCounter;
                                        //send CART 
                                        Task.Factory.StartNew(() =>
                                        {
                                            if (!string.IsNullOrEmpty(txtSerialNumber.Text.ToString()))
                                            {
                                                SendCART(txtCurrentItemModel.Text.ToString(), txtSerialNumber.Text.ToString(), difference.ToString(), weight.ToString(), isUnderWeight, isOverWeight, selectedLine.Id);
                                            }
                                        });

                                        //failedRecords.Add(record);
                                        //if (failedRecords.Count >= 5)
                                        //{
                                        //    //send email or block app 
                                        //}
                                    }
                                    else
                                    {
                                        goodCounter++;
                                        txtGoodCounter.Text = "" + goodCounter;
                                    }
                                    worker.ScaleRecord(record, OperationOption.create);
                                    Log(Level.Info, "Record was successfully saved");
                                }
                                else
                                {
                                    displayMessage("El valor de peso no es valido");
                                }
                            }
                        }
                        else
                        {
                            displayMessage("Debe ingresar un valor valido como Numero de serie...");
                        }

                    }
                    else
                    {
                        displayMessage("Debe ingresar un valor valido como Numero de Parte...");
                    }
                }
                else
                {
                    displayMessage("Debe seleccionar linea para guardar cambios...");
                }
                isMainOperationWorking = false;
                txtPartNumber.Text = String.Empty;
                txtSerialNumber.Text = String.Empty;
                txtPartNumber.Focus();
            }
            // updateScreenWeight.Start();
        }


        private void comboLines_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if is rework and they change line selection, rework set up will be reset
            if (isRework)
            {
                isRework = false;
                _selectedScaleReworkOTPListItem = null;
                lblOTP.Invoke((MethodInvoker)(() =>
                {
                    lblOTP.Text = "OTP: ";
                    lblOTP.Visible = false;
                }));
                isReworkCheckbox.Checked = false;
                txtSerialNumber.Invoke((MethodInvoker)(() =>
                {
                    txtSerialNumber.Text = "";
                    txtSerialNumber.Focus();
                }));
                txtCurrentItemModel.Invoke((MethodInvoker)(() => { txtCurrentItemModel.Text = "Linea no esta corriendo"; }));
                txtCurrentUPC.Invoke((MethodInvoker)(() => { txtCurrentUPC.Text = ""; }));
                txtSpecWeight1.Invoke((MethodInvoker)(() => txtSpecWeight1.Text = ""));
                txtMinTolerance1.Invoke((MethodInvoker)(() => txtMinTolerance1.Text = "NA"));
                txtMaxTolerance1.Invoke((MethodInvoker)(() => txtMaxTolerance1.Text = "NA"));
            }
            if (comboLines.SelectedItem != null)
            {
                var lineName = comboLines.SelectedItem.ToString();
                foreach (var line in availableLines)
                {
                    if (line.Alias.Equals(lineName, StringComparison.InvariantCultureIgnoreCase))
                    {
                        selectedLine = line;
                        break;
                    }
                }
                //if (selectedLine != null)
                //{
                //    //on line changed selection also update UPC on the line 
                getCurrentProductionItem();
                txtPartNumber.Focus();
            }
        }
        /// <summary>
        /// reformulate this
        /// </summary>
        /// <returns></returns>
        private bool CurrentOTPIsValid()
        {
            if (_selectedScaleReworkOTPListItem != null)
            {
                var today = DateTime.Now;
                //expiration date is above 
                if (_selectedScaleReworkOTPListItem.ExpirationDate.Date > today.Date)
                {
                    return true;
                }
                //timestamp is less than otp expiration date
                if (today.Date <= _selectedScaleReworkOTPListItem.ExpirationDate.Date)
                {
                    if (today.Hour <= _selectedScaleReworkOTPListItem.ExpirationHour)
                    {
                        if (today.Minute <= _selectedScaleReworkOTPListItem.ExpirationMinute)
                        {
                            return true;
                        }
                        else
                        {
                            //si la hora es menor pero el minuto es mayor es valido
                            if (today.Hour < _selectedScaleReworkOTPListItem.ExpirationHour && today.Minute > _selectedScaleReworkOTPListItem.ExpirationMinute)
                            {
                                return true;
                            }
                            else
                            {
                                //si la hr es la misma y el minuto es mayor es invalido
                                if (today.Hour == _selectedScaleReworkOTPListItem.ExpirationHour && today.Minute > _selectedScaleReworkOTPListItem.ExpirationMinute)
                                {
                                    return false;
                                }
                                else
                                {
                                    return true;
                                }
                            }
                        }
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            return false;
        }

        private void isReworkCheckbox_CheckedChanged(object sender, EventArgs e)
        {

            if (isReworkCheckbox.Checked)
            {
                if (selectedLine != null)
                {
                    RequestOTPAccessForm rof = new RequestOTPAccessForm(worker, selectedLine);
                    rof.FormClosed += new FormClosedEventHandler((s, ea) =>
                    {
                        _selectedScaleReworkOTPListItem = rof._lastScaleReworkOTP;
                        if (_selectedScaleReworkOTPListItem != null)
                        {
                            lblOTP.Invoke((MethodInvoker)(() =>
                            {
                                lblOTP.Text = "OTP: " + _selectedScaleReworkOTPListItem.OTP + " Expira: " + _selectedScaleReworkOTPListItem.ExpirationDate.Date.ToShortDateString() + " " + _selectedScaleReworkOTPListItem.ExpirationHour + " : " + _selectedScaleReworkOTPListItem.ExpirationMinute;
                                lblOTP.Visible = true;
                                //set visual indicators
                                txtCurrentItemModel.Text = "Retrabajo - " + _selectedScaleReworkOTPListItem.ItemNumber;
                                var sproduct = scaleproducts.Where(x => x.Name.Equals(_selectedScaleReworkOTPListItem.ItemNumber, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();
                                if (sproduct != null)
                                {
                                    txtCurrentUPC.Invoke((MethodInvoker)(() => { txtCurrentUPC.Text = sproduct.Code; }));
                                    txtSpecWeight1.Invoke((MethodInvoker)(() => txtSpecWeight1.Text = "" + sproduct.Weight));
                                    txtMinTolerance1.Invoke((MethodInvoker)(() => txtMinTolerance1.Text = "" + sproduct.MinTolerance));
                                    txtMaxTolerance1.Invoke((MethodInvoker)(() => txtMaxTolerance1.Text = "" + sproduct.MaxTolerance));
                                }
                            }));
                        }
                        else
                        {
                            isReworkCheckbox.Checked = false;
                            txtCurrentUPC.Invoke((MethodInvoker)(() => { txtCurrentUPC.Text = ""; }));
                            txtSpecWeight1.Invoke((MethodInvoker)(() => txtSpecWeight1.Text = ""));
                            txtMinTolerance1.Invoke((MethodInvoker)(() => txtMinTolerance1.Text = "NA"));
                            txtMaxTolerance1.Invoke((MethodInvoker)(() => txtMaxTolerance1.Text = "NA"));
                            txtCurrentItemModel.Invoke((MethodInvoker)(() => txtCurrentItemModel.Text = ""));
                            displayMessage("No se encontro OTP valido o existente para esta linea, favor de verificar e intentar de nuevo...");
                        }
                        txtPartNumber.Focus();
                    });
                    rof.Show();
                    //comboReworkOptions.Visible = isRework;
                    //lblReworkMotive.Visible = isRework;                
                }
                else
                {
                    displayMessage("Debe seleccionar linea...");
                }
            }
            else
            {
                lblOTP.Text = "OTP:";
                lblOTP.Visible = false;
                _selectedScaleReworkOTPListItem = null;
                isRework = false;
                isReworkCheckbox.Checked = false;
                txtCurrentUPC.Invoke((MethodInvoker)(() => { txtCurrentUPC.Text = ""; }));
                txtSpecWeight1.Invoke((MethodInvoker)(() => txtSpecWeight1.Text = ""));
                txtMinTolerance1.Invoke((MethodInvoker)(() => txtMinTolerance1.Text = "NA"));
                txtMaxTolerance1.Invoke((MethodInvoker)(() => txtMaxTolerance1.Text = "NA"));
                txtCurrentItemModel.Invoke((MethodInvoker)(() => txtCurrentItemModel.Text = ""));
                selectedLine = null;
                comboLines.Invoke((MethodInvoker)(() => { comboLines.SelectedIndex = -1; }));
            }
            isRework = isReworkCheckbox.Checked;
        }

        private void settingsFormClosed(object sender, FormClosedEventArgs e)
        {
            //when settings form is closed then get scale products records to update...
            GetScaleProducts();
        }

        private void BtnSettings_Click(object sender, EventArgs e)
        {
            RequestAccessForm requestPassword = new RequestAccessForm();
            if (requestPassword.ShowDialog() == DialogResult.OK)
            {
                settingsForm = new SettingsForm(worker);
                settingsForm.FormClosed += new FormClosedEventHandler(settingsFormClosed);
                settingsForm.Show();
            }
        }

        private void pushPending()
        {
            Trace.TraceInformation("push pending started at :" + DateTime.Now);
            Trace.Flush();
            var getResponse = worker.GetOfflineScaleRecords();
            if (getResponse.Result == ApplicationServiceResult.Success)
            {
                var items = getResponse.Payload.ToList();

                foreach (var item in items)
                {
                    Trace.TraceInformation("attempting to send offline record : " + item.record.ToString());
                    Trace.Flush();
                    worker.ScaleRecord(item.record, item.option);
                }
                //after saving the record then attempt to delete the file
                try
                {
                    worker.DeleteFile();
                }
                catch (Exception ex)
                {
                    //eat this quietly
                    Trace.TraceInformation("Error ocurred while pushing pending: " + ex.Message + " : " + ex.InnerException);
                    Trace.Flush();
                    return;
                }
            }
            else
            {
                Trace.TraceInformation("error while getting offline scale records");
                Trace.Flush();
            }
        }


        private void btn_Click(object sender, EventArgs e)
        {
            //scan();
            //var saveResponse = worker.SaveOfflineScaleRecord(new ScaleRecord()
            //{
            //    CreatedDate = DateTime.Now,
            //    CurrentUPC = "025454000",
            //    Id = 0,
            //    IsOverWeight = true,
            //    IsUnderWeight = false,
            //    IsValidToSpec = false,
            //    LineId = 1,
            //    SerialNumber = "Serial12345",
            //    Weight = 2.2,
            //    WeightDifference = 0.250
            //}, OperationOption.create);

            var lineId = selectedLine.Id;
            SendCART("itemNoTest", "2QWETY123", "No diff", "0.1", false, true, 19);


        }

        private void button1_Click(object sender, EventArgs e)
        {
            pushPending();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            PortReaderWorker.ClosePort(scaleSerialPort);
            KillThreads();
            Application.Exit();
            Environment.Exit(0);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            RegisterService();
        }

        private void txtPartNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                if (!string.IsNullOrEmpty(txtPartNumber.Text))
                {
                    txtSerialNumber.Focus();
                }
                else
                {
                    //txtPartNumber.Text = String.Empty;
                    //txtPartNumber.Focus();
                }
            }
        }

        private void RefreshBtn_Click(object sender, EventArgs e)
        {
            txtScaleWeight.Invoke((MethodInvoker)(() =>
            {
                GetProductionItems();
                getCurrentProductionItem();
                GetScaleProducts();
            }
           ));
        }

        private void generarOTPRetrabajoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CreateReworkForm crf = new CreateReworkForm(worker);
            crf.Show();
        }

        private void consultarOTPSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ViewOTPSForm vof = new ViewOTPSForm(worker);
            vof.Show();
        }

        private void buscarNumeroDeSerieToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SearchSerialNumberForm srf = new SearchSerialNumberForm(worker);
            srf.Show();
        }
    }
}
