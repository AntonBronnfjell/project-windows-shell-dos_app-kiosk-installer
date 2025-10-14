namespace MTDScaleMachines
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.comboLines = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtCurrentUPC = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtSerialNumber = new System.Windows.Forms.TextBox();
            this.scaleSerialPort = new System.IO.Ports.SerialPort(this.components);
            this.label6 = new System.Windows.Forms.Label();
            this.txtSpecWeight1 = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtScaleWeight = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtMinTolerance1 = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtMaxTolerance1 = new System.Windows.Forms.TextBox();
            this.lblLineCurrentPort = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.isReworkCheckbox = new System.Windows.Forms.CheckBox();
            this.txtCurrentItemModel = new System.Windows.Forms.TextBox();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.BtnSettings = new System.Windows.Forms.Button();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.lblDriver = new System.Windows.Forms.Label();
            this.btn = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.txtSpecWeight2 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtMinTolerance2 = new System.Windows.Forms.TextBox();
            this.txtMaxTolerance2 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.txtPartNumber = new System.Windows.Forms.TextBox();
            this.RefreshBtn = new System.Windows.Forms.Button();
            this.comboReworkOptions = new System.Windows.Forms.ComboBox();
            this.lblReworkMotive = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label13 = new System.Windows.Forms.Label();
            this.listBoxSchedules = new System.Windows.Forms.ListBox();
            this.lblLastBroadcast = new System.Windows.Forms.Label();
            this.txtProduced = new System.Windows.Forms.TextBox();
            this.txtScanned = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.txtGoodCounter = new System.Windows.Forms.TextBox();
            this.txtBadCounter = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.lblSyncCounter = new System.Windows.Forms.Label();
            this.txtOnline = new System.Windows.Forms.TextBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.opcionesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.generarOTPRetrabajoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.consultarOTPSToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.busquedaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.buscarNumeroDeSerieToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblOTP = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // comboLines
            // 
            this.comboLines.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboLines.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboLines.FormattingEnabled = true;
            this.comboLines.Location = new System.Drawing.Point(116, 40);
            this.comboLines.Name = "comboLines";
            this.comboLines.Size = new System.Drawing.Size(140, 33);
            this.comboLines.TabIndex = 0;
            this.comboLines.SelectedIndexChanged += new System.EventHandler(this.comboLines_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(20, 166);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(226, 36);
            this.label1.TabIndex = 2;
            this.label1.Text = "UPC Permitidos";
            // 
            // txtCurrentUPC
            // 
            this.txtCurrentUPC.Enabled = false;
            this.txtCurrentUPC.Font = new System.Drawing.Font("Microsoft Sans Serif", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCurrentUPC.Location = new System.Drawing.Point(26, 206);
            this.txtCurrentUPC.Name = "txtCurrentUPC";
            this.txtCurrentUPC.ReadOnly = true;
            this.txtCurrentUPC.Size = new System.Drawing.Size(588, 41);
            this.txtCurrentUPC.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(21, 39);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(95, 31);
            this.label3.TabIndex = 7;
            this.label3.Text = "Linea :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(20, 388);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(180, 36);
            this.label5.TabIndex = 9;
            this.label5.Text = "No de Serie:";
            // 
            // txtSerialNumber
            // 
            this.txtSerialNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSerialNumber.Location = new System.Drawing.Point(26, 430);
            this.txtSerialNumber.Name = "txtSerialNumber";
            this.txtSerialNumber.Size = new System.Drawing.Size(577, 53);
            this.txtSerialNumber.TabIndex = 44;
            this.txtSerialNumber.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSerialNumber_KeyPress);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(659, 369);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(78, 24);
            this.label6.TabIndex = 11;
            this.label6.Text = "Peso  1:";
            // 
            // txtSpecWeight1
            // 
            this.txtSpecWeight1.Enabled = false;
            this.txtSpecWeight1.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSpecWeight1.Location = new System.Drawing.Point(743, 353);
            this.txtSpecWeight1.Name = "txtSpecWeight1";
            this.txtSpecWeight1.Size = new System.Drawing.Size(126, 45);
            this.txtSpecWeight1.TabIndex = 12;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(629, 97);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(183, 26);
            this.label7.TabIndex = 13;
            this.label7.Text = "Peso en Balanza:";
            // 
            // txtScaleWeight
            // 
            this.txtScaleWeight.Enabled = false;
            this.txtScaleWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 140F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtScaleWeight.ForeColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtScaleWeight.Location = new System.Drawing.Point(634, 126);
            this.txtScaleWeight.Name = "txtScaleWeight";
            this.txtScaleWeight.ReadOnly = true;
            this.txtScaleWeight.Size = new System.Drawing.Size(540, 219);
            this.txtScaleWeight.TabIndex = 14;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(713, 408);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(75, 24);
            this.label8.TabIndex = 15;
            this.label8.Text = "TL1 ( - )";
            // 
            // txtMinTolerance1
            // 
            this.txtMinTolerance1.Enabled = false;
            this.txtMinTolerance1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMinTolerance1.Location = new System.Drawing.Point(794, 405);
            this.txtMinTolerance1.Name = "txtMinTolerance1";
            this.txtMinTolerance1.Size = new System.Drawing.Size(75, 29);
            this.txtMinTolerance1.TabIndex = 16;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(713, 440);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(80, 24);
            this.label9.TabIndex = 17;
            this.label9.Text = "TL1 ( + )";
            // 
            // txtMaxTolerance1
            // 
            this.txtMaxTolerance1.Enabled = false;
            this.txtMaxTolerance1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaxTolerance1.Location = new System.Drawing.Point(794, 438);
            this.txtMaxTolerance1.Name = "txtMaxTolerance1";
            this.txtMaxTolerance1.Size = new System.Drawing.Size(75, 29);
            this.txtMaxTolerance1.TabIndex = 18;
            // 
            // lblLineCurrentPort
            // 
            this.lblLineCurrentPort.AutoSize = true;
            this.lblLineCurrentPort.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLineCurrentPort.Location = new System.Drawing.Point(1016, 611);
            this.lblLineCurrentPort.Name = "lblLineCurrentPort";
            this.lblLineCurrentPort.Size = new System.Drawing.Size(91, 13);
            this.lblLineCurrentPort.TabIndex = 19;
            this.lblLineCurrentPort.Text = "Puerto Asignado: ";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(20, 83);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(269, 36);
            this.label11.TabIndex = 23;
            this.label11.Text = "Modelos Corriendo";
            // 
            // isReworkCheckbox
            // 
            this.isReworkCheckbox.AutoSize = true;
            this.isReworkCheckbox.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.isReworkCheckbox.Location = new System.Drawing.Point(27, 259);
            this.isReworkCheckbox.Name = "isReworkCheckbox";
            this.isReworkCheckbox.Size = new System.Drawing.Size(215, 33);
            this.isReworkCheckbox.TabIndex = 24;
            this.isReworkCheckbox.Text = "Indicar Retrabajo";
            this.isReworkCheckbox.UseVisualStyleBackColor = true;
            this.isReworkCheckbox.CheckedChanged += new System.EventHandler(this.isReworkCheckbox_CheckedChanged);
            // 
            // txtCurrentItemModel
            // 
            this.txtCurrentItemModel.Enabled = false;
            this.txtCurrentItemModel.Font = new System.Drawing.Font("Microsoft Sans Serif", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCurrentItemModel.Location = new System.Drawing.Point(25, 123);
            this.txtCurrentItemModel.Name = "txtCurrentItemModel";
            this.txtCurrentItemModel.ReadOnly = true;
            this.txtCurrentItemModel.Size = new System.Drawing.Size(589, 41);
            this.txtCurrentItemModel.TabIndex = 25;
            // 
            // txtResult
            // 
            this.txtResult.Enabled = false;
            this.txtResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 100F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtResult.Location = new System.Drawing.Point(26, 489);
            this.txtResult.Name = "txtResult";
            this.txtResult.ReadOnly = true;
            this.txtResult.Size = new System.Drawing.Size(972, 158);
            this.txtResult.TabIndex = 26;
            // 
            // BtnSettings
            // 
            this.BtnSettings.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnSettings.Location = new System.Drawing.Point(888, 75);
            this.BtnSettings.Name = "BtnSettings";
            this.BtnSettings.Size = new System.Drawing.Size(110, 32);
            this.BtnSettings.TabIndex = 30;
            this.BtnSettings.Text = "Opciones";
            this.BtnSettings.UseVisualStyleBackColor = true;
            this.BtnSettings.Click += new System.EventHandler(this.BtnSettings_Click);
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Location = new System.Drawing.Point(27, 655);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(971, 69);
            this.listBox1.TabIndex = 31;
            // 
            // lblDriver
            // 
            this.lblDriver.AutoSize = true;
            this.lblDriver.Location = new System.Drawing.Point(1016, 635);
            this.lblDriver.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDriver.Name = "lblDriver";
            this.lblDriver.Size = new System.Drawing.Size(33, 13);
            this.lblDriver.TabIndex = 32;
            this.lblDriver.Text = "driver";
            // 
            // btn
            // 
            this.btn.Location = new System.Drawing.Point(1041, 48);
            this.btn.Margin = new System.Windows.Forms.Padding(2);
            this.btn.Name = "btn";
            this.btn.Size = new System.Drawing.Size(56, 19);
            this.btn.TabIndex = 33;
            this.btn.Text = "button1";
            this.btn.UseVisualStyleBackColor = true;
            this.btn.Click += new System.EventHandler(this.btn_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(1032, 75);
            this.button1.Margin = new System.Windows.Forms.Padding(2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(85, 19);
            this.button1.TabIndex = 34;
            this.button1.Text = "offline test";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtSpecWeight2
            // 
            this.txtSpecWeight2.Enabled = false;
            this.txtSpecWeight2.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSpecWeight2.Location = new System.Drawing.Point(1004, 357);
            this.txtSpecWeight2.Name = "txtSpecWeight2";
            this.txtSpecWeight2.Size = new System.Drawing.Size(134, 45);
            this.txtSpecWeight2.TabIndex = 36;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(920, 372);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 24);
            this.label2.TabIndex = 37;
            this.label2.Text = "Peso  2:";
            // 
            // txtMinTolerance2
            // 
            this.txtMinTolerance2.Enabled = false;
            this.txtMinTolerance2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMinTolerance2.Location = new System.Drawing.Point(1063, 405);
            this.txtMinTolerance2.Name = "txtMinTolerance2";
            this.txtMinTolerance2.Size = new System.Drawing.Size(75, 29);
            this.txtMinTolerance2.TabIndex = 38;
            // 
            // txtMaxTolerance2
            // 
            this.txtMaxTolerance2.Enabled = false;
            this.txtMaxTolerance2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaxTolerance2.Location = new System.Drawing.Point(1063, 438);
            this.txtMaxTolerance2.Name = "txtMaxTolerance2";
            this.txtMaxTolerance2.Size = new System.Drawing.Size(75, 29);
            this.txtMaxTolerance2.TabIndex = 39;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(979, 408);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(75, 24);
            this.label4.TabIndex = 40;
            this.label4.Text = "TL2 ( - )";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(979, 441);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(80, 24);
            this.label10.TabIndex = 41;
            this.label10.Text = "TL2 ( + )";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(20, 295);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(181, 36);
            this.label12.TabIndex = 42;
            this.label12.Text = "No de Parte:";
            // 
            // txtPartNumber
            // 
            this.txtPartNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPartNumber.Location = new System.Drawing.Point(26, 334);
            this.txtPartNumber.Name = "txtPartNumber";
            this.txtPartNumber.Size = new System.Drawing.Size(577, 53);
            this.txtPartNumber.TabIndex = 43;
            this.txtPartNumber.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPartNumber_KeyPress);
            // 
            // RefreshBtn
            // 
            this.RefreshBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RefreshBtn.Location = new System.Drawing.Point(888, 12);
            this.RefreshBtn.Name = "RefreshBtn";
            this.RefreshBtn.Size = new System.Drawing.Size(110, 51);
            this.RefreshBtn.TabIndex = 45;
            this.RefreshBtn.Text = "Actualizar";
            this.RefreshBtn.UseVisualStyleBackColor = true;
            this.RefreshBtn.Click += new System.EventHandler(this.RefreshBtn_Click);
            // 
            // comboReworkOptions
            // 
            this.comboReworkOptions.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboReworkOptions.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboReworkOptions.FormattingEnabled = true;
            this.comboReworkOptions.Location = new System.Drawing.Point(899, 292);
            this.comboReworkOptions.Name = "comboReworkOptions";
            this.comboReworkOptions.Size = new System.Drawing.Size(264, 39);
            this.comboReworkOptions.TabIndex = 48;
            // 
            // lblReworkMotive
            // 
            this.lblReworkMotive.AutoSize = true;
            this.lblReworkMotive.Font = new System.Drawing.Font("Microsoft Sans Serif", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReworkMotive.Location = new System.Drawing.Point(789, 298);
            this.lblReworkMotive.Name = "lblReworkMotive";
            this.lblReworkMotive.Size = new System.Drawing.Size(90, 29);
            this.lblReworkMotive.TabIndex = 49;
            this.lblReworkMotive.Text = "Motivo:";
            // 
            // pictureBox1
            // 
            this.pictureBox1.InitialImage = null;
            this.pictureBox1.Location = new System.Drawing.Point(1019, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(238, 94);
            this.pictureBox1.TabIndex = 35;
            this.pictureBox1.TabStop = false;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(1015, 476);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(184, 17);
            this.label13.TabIndex = 50;
            this.label13.Text = "Schedule(s) mas recientes :";
            // 
            // listBoxSchedules
            // 
            this.listBoxSchedules.FormattingEnabled = true;
            this.listBoxSchedules.Location = new System.Drawing.Point(1019, 500);
            this.listBoxSchedules.Name = "listBoxSchedules";
            this.listBoxSchedules.Size = new System.Drawing.Size(223, 82);
            this.listBoxSchedules.TabIndex = 51;
            // 
            // lblLastBroadcast
            // 
            this.lblLastBroadcast.AutoSize = true;
            this.lblLastBroadcast.Location = new System.Drawing.Point(1017, 691);
            this.lblLastBroadcast.Name = "lblLastBroadcast";
            this.lblLastBroadcast.Size = new System.Drawing.Size(111, 13);
            this.lblLastBroadcast.TabIndex = 52;
            this.lblLastBroadcast.Text = "Ultima transmision SB:";
            // 
            // txtProduced
            // 
            this.txtProduced.Enabled = false;
            this.txtProduced.Font = new System.Drawing.Font("Microsoft Sans Serif", 23F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProduced.Location = new System.Drawing.Point(300, 37);
            this.txtProduced.Name = "txtProduced";
            this.txtProduced.Size = new System.Drawing.Size(104, 42);
            this.txtProduced.TabIndex = 54;
            // 
            // txtScanned
            // 
            this.txtScanned.Enabled = false;
            this.txtScanned.Font = new System.Drawing.Font("Microsoft Sans Serif", 23F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtScanned.Location = new System.Drawing.Point(429, 36);
            this.txtScanned.Name = "txtScanned";
            this.txtScanned.Size = new System.Drawing.Size(103, 42);
            this.txtScanned.TabIndex = 55;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(297, 21);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(101, 13);
            this.label14.TabIndex = 56;
            this.label14.Text = "* Producidas en HJ:";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(426, 20);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(69, 13);
            this.label15.TabIndex = 57;
            this.label15.Text = "Escaneadas:";
            // 
            // txtGoodCounter
            // 
            this.txtGoodCounter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.txtGoodCounter.Enabled = false;
            this.txtGoodCounter.Font = new System.Drawing.Font("Microsoft Sans Serif", 23F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGoodCounter.Location = new System.Drawing.Point(557, 36);
            this.txtGoodCounter.Name = "txtGoodCounter";
            this.txtGoodCounter.Size = new System.Drawing.Size(106, 42);
            this.txtGoodCounter.TabIndex = 58;
            // 
            // txtBadCounter
            // 
            this.txtBadCounter.BackColor = System.Drawing.Color.Red;
            this.txtBadCounter.Enabled = false;
            this.txtBadCounter.Font = new System.Drawing.Font("Microsoft Sans Serif", 23F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBadCounter.Location = new System.Drawing.Point(688, 36);
            this.txtBadCounter.Name = "txtBadCounter";
            this.txtBadCounter.Size = new System.Drawing.Size(107, 42);
            this.txtBadCounter.TabIndex = 59;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(554, 20);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(46, 13);
            this.label16.TabIndex = 60;
            this.label16.Text = "Buenas:";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(685, 20);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(38, 13);
            this.label17.TabIndex = 61;
            this.label17.Text = "Malas:";
            // 
            // lblSyncCounter
            // 
            this.lblSyncCounter.AutoSize = true;
            this.lblSyncCounter.Location = new System.Drawing.Point(1017, 661);
            this.lblSyncCounter.Name = "lblSyncCounter";
            this.lblSyncCounter.Size = new System.Drawing.Size(177, 13);
            this.lblSyncCounter.TabIndex = 62;
            this.lblSyncCounter.Text = "Segundos para sincronizar 0 de 120";
            // 
            // txtOnline
            // 
            this.txtOnline.ForeColor = System.Drawing.SystemColors.Window;
            this.txtOnline.Location = new System.Drawing.Point(1018, 592);
            this.txtOnline.Name = "txtOnline";
            this.txtOnline.ReadOnly = true;
            this.txtOnline.Size = new System.Drawing.Size(240, 20);
            this.txtOnline.TabIndex = 64;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.opcionesToolStripMenuItem,
            this.busquedaToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1272, 29);
            this.menuStrip1.TabIndex = 65;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // opcionesToolStripMenuItem
            // 
            this.opcionesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.generarOTPRetrabajoToolStripMenuItem,
            this.consultarOTPSToolStripMenuItem});
            this.opcionesToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.opcionesToolStripMenuItem.Name = "opcionesToolStripMenuItem";
            this.opcionesToolStripMenuItem.Size = new System.Drawing.Size(59, 25);
            this.opcionesToolStripMenuItem.Text = "OTPS";
            // 
            // generarOTPRetrabajoToolStripMenuItem
            // 
            this.generarOTPRetrabajoToolStripMenuItem.Name = "generarOTPRetrabajoToolStripMenuItem";
            this.generarOTPRetrabajoToolStripMenuItem.Size = new System.Drawing.Size(239, 26);
            this.generarOTPRetrabajoToolStripMenuItem.Text = "Generar OTP Retrabajo";
            this.generarOTPRetrabajoToolStripMenuItem.Click += new System.EventHandler(this.generarOTPRetrabajoToolStripMenuItem_Click);
            // 
            // consultarOTPSToolStripMenuItem
            // 
            this.consultarOTPSToolStripMenuItem.Name = "consultarOTPSToolStripMenuItem";
            this.consultarOTPSToolStripMenuItem.Size = new System.Drawing.Size(239, 26);
            this.consultarOTPSToolStripMenuItem.Text = "Consultar OTPS";
            this.consultarOTPSToolStripMenuItem.Click += new System.EventHandler(this.consultarOTPSToolStripMenuItem_Click);
            // 
            // busquedaToolStripMenuItem
            // 
            this.busquedaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.buscarNumeroDeSerieToolStripMenuItem});
            this.busquedaToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.busquedaToolStripMenuItem.Name = "busquedaToolStripMenuItem";
            this.busquedaToolStripMenuItem.Size = new System.Drawing.Size(90, 25);
            this.busquedaToolStripMenuItem.Text = "Busqueda";
            // 
            // buscarNumeroDeSerieToolStripMenuItem
            // 
            this.buscarNumeroDeSerieToolStripMenuItem.Name = "buscarNumeroDeSerieToolStripMenuItem";
            this.buscarNumeroDeSerieToolStripMenuItem.Size = new System.Drawing.Size(248, 26);
            this.buscarNumeroDeSerieToolStripMenuItem.Text = "Buscar Numero de Serie";
            this.buscarNumeroDeSerieToolStripMenuItem.Click += new System.EventHandler(this.buscarNumeroDeSerieToolStripMenuItem_Click);
            // 
            // lblOTP
            // 
            this.lblOTP.AutoSize = true;
            this.lblOTP.Location = new System.Drawing.Point(244, 270);
            this.lblOTP.Name = "lblOTP";
            this.lblOTP.Size = new System.Drawing.Size(32, 13);
            this.lblOTP.TabIndex = 66;
            this.lblOTP.Text = "OTP:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1272, 743);
            this.Controls.Add(this.lblOTP);
            this.Controls.Add(this.txtOnline);
            this.Controls.Add(this.lblSyncCounter);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.txtBadCounter);
            this.Controls.Add(this.txtGoodCounter);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.txtScanned);
            this.Controls.Add(this.txtProduced);
            this.Controls.Add(this.lblLastBroadcast);
            this.Controls.Add(this.listBoxSchedules);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.lblReworkMotive);
            this.Controls.Add(this.comboReworkOptions);
            this.Controls.Add(this.RefreshBtn);
            this.Controls.Add(this.txtPartNumber);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtMaxTolerance2);
            this.Controls.Add(this.txtMinTolerance2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtSpecWeight2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btn);
            this.Controls.Add(this.lblDriver);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.BtnSettings);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.txtCurrentItemModel);
            this.Controls.Add(this.isReworkCheckbox);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.lblLineCurrentPort);
            this.Controls.Add(this.txtMaxTolerance1);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txtMinTolerance1);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtScaleWeight);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtSpecWeight1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtSerialNumber);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtCurrentUPC);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.comboLines);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "MTD Balanzas Produccion v1.5.20";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboLines;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtCurrentUPC;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtSerialNumber;
        private System.IO.Ports.SerialPort scaleSerialPort;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtSpecWeight1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtScaleWeight;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtMinTolerance1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtMaxTolerance1;
        private System.Windows.Forms.Label lblLineCurrentPort;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.CheckBox isReworkCheckbox;
        private System.Windows.Forms.TextBox txtCurrentItemModel;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.Button BtnSettings;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Label lblDriver;
        private System.Windows.Forms.Button btn;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox txtSpecWeight2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtMinTolerance2;
        private System.Windows.Forms.TextBox txtMaxTolerance2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtPartNumber;
        private System.Windows.Forms.Button RefreshBtn;
        private System.Windows.Forms.ComboBox comboReworkOptions;
        private System.Windows.Forms.Label lblReworkMotive;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ListBox listBoxSchedules;
        private System.Windows.Forms.Label lblLastBroadcast;
        private System.Windows.Forms.TextBox txtProduced;
        private System.Windows.Forms.TextBox txtScanned;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtGoodCounter;
        private System.Windows.Forms.TextBox txtBadCounter;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label lblSyncCounter;
        private System.Windows.Forms.TextBox txtOnline;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem opcionesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem generarOTPRetrabajoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem consultarOTPSToolStripMenuItem;
        private System.Windows.Forms.Label lblOTP;
        private System.Windows.Forms.ToolStripMenuItem busquedaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem buscarNumeroDeSerieToolStripMenuItem;
    }
}

