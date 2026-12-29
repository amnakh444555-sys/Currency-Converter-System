namespace CurrencyConverter
{
    partial class MinForm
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea6 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend6 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series6 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.pnlsidebar = new System.Windows.Forms.Panel();
            this.btnRates = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnHistory = new System.Windows.Forms.Button();
            this.btnFavorites = new System.Windows.Forms.Button();
            this.btnConverter = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.pnlConverter = new System.Windows.Forms.Panel();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.lblResult = new System.Windows.Forms.Label();
            this.btnConvert = new System.Windows.Forms.Button();
            this.btnSwap = new System.Windows.Forms.Button();
            this.cmbToCurrency = new System.Windows.Forms.ComboBox();
            this.cmbFromCurrency = new System.Windows.Forms.ComboBox();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.lblAmount = new System.Windows.Forms.Label();
            this.pnlRates = new System.Windows.Forms.Panel();
            this.btnImportRates = new System.Windows.Forms.Button();
            this.lblCurrencyCount = new System.Windows.Forms.Label();
            this.lblRatesDate = new System.Windows.Forms.Label();
            this.dgvRates = new System.Windows.Forms.DataGridView();
            this.colCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCurrency = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlFavorites = new System.Windows.Forms.Panel();
            this.btnRemoveFavorite = new System.Windows.Forms.Button();
            this.btnAddFavorite = new System.Windows.Forms.Button();
            this.dgvFavorites = new System.Windows.Forms.DataGridView();
            this.colFrom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblFavoritesTitle = new System.Windows.Forms.Label();
            this.pnlHistor = new System.Windows.Forms.Panel();
            this.lblAveragRate = new System.Windows.Forms.Label();
            this.lblMaxRate = new System.Windows.Forms.Label();
            this.lblMinRate = new System.Windows.Forms.Label();
            this.lblAvailableDays = new System.Windows.Forms.Label();
            this.chartHistor = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnAnalyze = new System.Windows.Forms.Button();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.cmbHistoryCurrency = new System.Windows.Forms.ComboBox();
            this.llHistoryTitle = new System.Windows.Forms.Label();
            this.pnlsidebar.SuspendLayout();
            this.pnlConverter.SuspendLayout();
            this.pnlRates.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRates)).BeginInit();
            this.pnlFavorites.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFavorites)).BeginInit();
            this.pnlHistor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartHistor)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlsidebar
            // 
            this.pnlsidebar.BackColor = System.Drawing.Color.Plum;
            this.pnlsidebar.Controls.Add(this.btnRates);
            this.pnlsidebar.Controls.Add(this.btnLogout);
            this.pnlsidebar.Controls.Add(this.btnHistory);
            this.pnlsidebar.Controls.Add(this.btnFavorites);
            this.pnlsidebar.Controls.Add(this.btnConverter);
            this.pnlsidebar.Controls.Add(this.btnHome);
            this.pnlsidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlsidebar.Name = "pnlsidebar";
            this.pnlsidebar.Size = new System.Drawing.Size(220, 750);
            this.pnlsidebar.TabIndex = 0;
            this.pnlsidebar.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlsidebar_Paint);
            // 
            // btnRates
            // 
            this.btnRates.BackColor = System.Drawing.Color.LightCoral;
            this.btnRates.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRates.ForeColor = System.Drawing.SystemColors.Window;
            this.btnRates.Location = new System.Drawing.Point(20, 173);
            this.btnRates.Name = "btnRates";
            this.btnRates.Size = new System.Drawing.Size(180, 45);
            this.btnRates.TabIndex = 5;
            this.btnRates.Text = "اسعار العملات";
            this.btnRates.UseVisualStyleBackColor = false;
            this.btnRates.Click += new System.EventHandler(this.btnRates_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.LightCoral;
            this.btnLogout.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnLogout.Location = new System.Drawing.Point(20, 54);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(180, 45);
            this.btnLogout.TabIndex = 4;
            this.btnLogout.Text = "تسجيل دخول";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnHistory
            // 
            this.btnHistory.BackColor = System.Drawing.Color.LightCoral;
            this.btnHistory.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHistory.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnHistory.Location = new System.Drawing.Point(20, 353);
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.Size = new System.Drawing.Size(180, 45);
            this.btnHistory.TabIndex = 3;
            this.btnHistory.Text = "التحليل التاريخي";
            this.btnHistory.UseVisualStyleBackColor = false;
            this.btnHistory.Click += new System.EventHandler(this.btnHistory_Click);
            // 
            // btnFavorites
            // 
            this.btnFavorites.BackColor = System.Drawing.Color.LightCoral;
            this.btnFavorites.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFavorites.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnFavorites.Location = new System.Drawing.Point(20, 292);
            this.btnFavorites.Name = "btnFavorites";
            this.btnFavorites.Size = new System.Drawing.Size(180, 45);
            this.btnFavorites.TabIndex = 2;
            this.btnFavorites.Text = "المفضلة";
            this.btnFavorites.UseVisualStyleBackColor = false;
            this.btnFavorites.Click += new System.EventHandler(this.btnFavorites_Click);
            // 
            // btnConverter
            // 
            this.btnConverter.BackColor = System.Drawing.Color.LightCoral;
            this.btnConverter.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConverter.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnConverter.Location = new System.Drawing.Point(20, 232);
            this.btnConverter.Name = "btnConverter";
            this.btnConverter.Size = new System.Drawing.Size(180, 45);
            this.btnConverter.TabIndex = 1;
            this.btnConverter.Text = "تحويل العملات";
            this.btnConverter.UseVisualStyleBackColor = false;
            this.btnConverter.Click += new System.EventHandler(this.btnConverter_Click);
            // 
            // btnHome
            // 
            this.btnHome.BackColor = System.Drawing.Color.LightCoral;
            this.btnHome.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHome.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnHome.Location = new System.Drawing.Point(20, 113);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(180, 45);
            this.btnHome.TabIndex = 0;
            this.btnHome.Text = "الرئيسية";
            this.btnHome.UseVisualStyleBackColor = false;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.MediumVioletRed;
            this.lblTitle.Location = new System.Drawing.Point(401, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(206, 31);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "نظام تحويل العملات";
            this.lblTitle.Click += new System.EventHandler(this.lblTitle_Click);
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblWelcome.Location = new System.Drawing.Point(426, 65);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(158, 20);
            this.lblWelcome.TabIndex = 2;
            this.lblWelcome.Text = "حول العملات بسهولة وسرعة";
            this.lblWelcome.Click += new System.EventHandler(this.label1_Click);
            // 
            // pnlConverter
            // 
            this.pnlConverter.BackColor = System.Drawing.Color.White;
            this.pnlConverter.Controls.Add(this.txtResult);
            this.pnlConverter.Controls.Add(this.lblResult);
            this.pnlConverter.Controls.Add(this.btnConvert);
            this.pnlConverter.Controls.Add(this.btnSwap);
            this.pnlConverter.Controls.Add(this.cmbToCurrency);
            this.pnlConverter.Controls.Add(this.cmbFromCurrency);
            this.pnlConverter.Controls.Add(this.txtAmount);
            this.pnlConverter.Controls.Add(this.lblAmount);
            this.pnlConverter.Location = new System.Drawing.Point(241, 104);
            this.pnlConverter.Name = "pnlConverter";
            this.pnlConverter.Size = new System.Drawing.Size(477, 350);
            this.pnlConverter.TabIndex = 3;
            // 
            // txtResult
            // 
            this.txtResult.Location = new System.Drawing.Point(281, 274);
            this.txtResult.Name = "txtResult";
            this.txtResult.ReadOnly = true;
            this.txtResult.Size = new System.Drawing.Size(180, 20);
            this.txtResult.TabIndex = 47;
            this.txtResult.TextChanged += new System.EventHandler(this.txtResult_TextChanged);
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResult.ForeColor = System.Drawing.Color.Plum;
            this.lblResult.Location = new System.Drawing.Point(411, 247);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(50, 24);
            this.lblResult.TabIndex = 46;
            this.lblResult.Text = "النتيجة";
            // 
            // btnConvert
            // 
            this.btnConvert.Location = new System.Drawing.Point(143, 18);
            this.btnConvert.Name = "btnConvert";
            this.btnConvert.Size = new System.Drawing.Size(180, 45);
            this.btnConvert.TabIndex = 45;
            this.btnConvert.Text = "تحويل";
            this.btnConvert.UseVisualStyleBackColor = true;
            this.btnConvert.Click += new System.EventHandler(this.btnConvert_Click);
            // 
            // btnSwap
            // 
            this.btnSwap.Location = new System.Drawing.Point(345, 203);
            this.btnSwap.Name = "btnSwap";
            this.btnSwap.Size = new System.Drawing.Size(45, 30);
            this.btnSwap.TabIndex = 4;
            this.btnSwap.Text = "⇅";
            this.btnSwap.UseVisualStyleBackColor = true;
            this.btnSwap.Click += new System.EventHandler(this.btnSwap_Click);
            // 
            // cmbToCurrency
            // 
            this.cmbToCurrency.FormattingEnabled = true;
            this.cmbToCurrency.Items.AddRange(new object[] {
            "USD",
            "",
            "ILS",
            "",
            "JOD",
            "",
            "EGP",
            "",
            "SAR",
            "",
            "AED",
            "",
            "KWD",
            "",
            "QAR",
            "",
            "BHD",
            "",
            "OMR",
            "",
            "TRY"});
            this.cmbToCurrency.Location = new System.Drawing.Point(281, 164);
            this.cmbToCurrency.Name = "cmbToCurrency";
            this.cmbToCurrency.Size = new System.Drawing.Size(180, 21);
            this.cmbToCurrency.TabIndex = 3;
            this.cmbToCurrency.SelectedIndexChanged += new System.EventHandler(this.cmbToCurrency_SelectedIndexChanged);
            // 
            // cmbFromCurrency
            // 
            this.cmbFromCurrency.FormattingEnabled = true;
            this.cmbFromCurrency.Items.AddRange(new object[] {
            "USD",
            "ILS",
            "JOD",
            "EGP",
            "SAR",
            "AED",
            "KWD",
            "QAR",
            "BHR",
            "OMR",
            "TRY"});
            this.cmbFromCurrency.Location = new System.Drawing.Point(281, 128);
            this.cmbFromCurrency.Name = "cmbFromCurrency";
            this.cmbFromCurrency.Size = new System.Drawing.Size(180, 21);
            this.cmbFromCurrency.TabIndex = 2;
            // 
            // txtAmount
            // 
            this.txtAmount.Location = new System.Drawing.Point(314, 82);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(100, 20);
            this.txtAmount.TabIndex = 1;
            this.txtAmount.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // lblAmount
            // 
            this.lblAmount.AutoSize = true;
            this.lblAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAmount.Location = new System.Drawing.Point(420, 80);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(41, 20);
            this.lblAmount.TabIndex = 0;
            this.lblAmount.Text = "المبلغ";
            // 
            // pnlRates
            // 
            this.pnlRates.Controls.Add(this.btnImportRates);
            this.pnlRates.Controls.Add(this.lblCurrencyCount);
            this.pnlRates.Controls.Add(this.lblRatesDate);
            this.pnlRates.Controls.Add(this.dgvRates);
            this.pnlRates.Controls.Add(this.label1);
            this.pnlRates.Location = new System.Drawing.Point(241, 104);
            this.pnlRates.Name = "pnlRates";
            this.pnlRates.Size = new System.Drawing.Size(500, 350);
            this.pnlRates.TabIndex = 4;
            // 
            // btnImportRates
            // 
            this.btnImportRates.Location = new System.Drawing.Point(183, 312);
            this.btnImportRates.Name = "btnImportRates";
            this.btnImportRates.Size = new System.Drawing.Size(160, 35);
            this.btnImportRates.TabIndex = 4;
            this.btnImportRates.Text = "استيراد ملفات الاسعار";
            this.btnImportRates.UseVisualStyleBackColor = true;
            this.btnImportRates.Click += new System.EventHandler(this.btnImportRates_Click);
            // 
            // lblCurrencyCount
            // 
            this.lblCurrencyCount.Location = new System.Drawing.Point(396, 47);
            this.lblCurrencyCount.Name = "lblCurrencyCount";
            this.lblCurrencyCount.Size = new System.Drawing.Size(84, 25);
            this.lblCurrencyCount.TabIndex = 3;
            this.lblCurrencyCount.Text = "عدد العملات";
            // 
            // lblRatesDate
            // 
            this.lblRatesDate.Location = new System.Drawing.Point(20, 47);
            this.lblRatesDate.Name = "lblRatesDate";
            this.lblRatesDate.Size = new System.Drawing.Size(89, 25);
            this.lblRatesDate.TabIndex = 2;
            this.lblRatesDate.Text = "تاريخ الاسعار";
            this.lblRatesDate.Click += new System.EventHandler(this.lblRatesDate_Click);
            // 
            // dgvRates
            // 
            this.dgvRates.AllowUserToAddRows = false;
            this.dgvRates.AllowUserToDeleteRows = false;
            this.dgvRates.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRates.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRates.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCode,
            this.colCurrency,
            this.colRate});
            this.dgvRates.Location = new System.Drawing.Point(20, 75);
            this.dgvRates.Name = "dgvRates";
            this.dgvRates.ReadOnly = true;
            this.dgvRates.RowHeadersVisible = false;
            this.dgvRates.Size = new System.Drawing.Size(460, 230);
            this.dgvRates.TabIndex = 1;
            // 
            // colCode
            // 
            this.colCode.HeaderText = "رمز العملة";
            this.colCode.Name = "colCode";
            this.colCode.ReadOnly = true;
            // 
            // colCurrency
            // 
            this.colCurrency.HeaderText = "اسم العملة";
            this.colCurrency.Name = "colCurrency";
            this.colCurrency.ReadOnly = true;
            // 
            // colRate
            // 
            this.colRate.HeaderText = "السعر مقابل الدولار";
            this.colRate.Name = "colRate";
            this.colRate.ReadOnly = true;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label1.Location = new System.Drawing.Point(160, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(180, 40);
            this.label1.TabIndex = 0;
            this.label1.Text = "اسعار العملات";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlFavorites
            // 
            this.pnlFavorites.Controls.Add(this.btnRemoveFavorite);
            this.pnlFavorites.Controls.Add(this.btnAddFavorite);
            this.pnlFavorites.Controls.Add(this.dgvFavorites);
            this.pnlFavorites.Controls.Add(this.lblFavoritesTitle);
            this.pnlFavorites.Location = new System.Drawing.Point(241, 104);
            this.pnlFavorites.Name = "pnlFavorites";
            this.pnlFavorites.Size = new System.Drawing.Size(500, 350);
            this.pnlFavorites.TabIndex = 5;
            this.pnlFavorites.Visible = false;
            // 
            // btnRemoveFavorite
            // 
            this.btnRemoveFavorite.Location = new System.Drawing.Point(50, 311);
            this.btnRemoveFavorite.Name = "btnRemoveFavorite";
            this.btnRemoveFavorite.Size = new System.Drawing.Size(150, 35);
            this.btnRemoveFavorite.TabIndex = 3;
            this.btnRemoveFavorite.Text = "حذف من المفضلة";
            this.btnRemoveFavorite.UseVisualStyleBackColor = true;
            this.btnRemoveFavorite.Click += new System.EventHandler(this.btnRemoveFavorite_Click);
            // 
            // btnAddFavorite
            // 
            this.btnAddFavorite.Location = new System.Drawing.Point(301, 312);
            this.btnAddFavorite.Name = "btnAddFavorite";
            this.btnAddFavorite.Size = new System.Drawing.Size(160, 35);
            this.btnAddFavorite.TabIndex = 2;
            this.btnAddFavorite.Text = "اضافة الى المفضلة";
            this.btnAddFavorite.UseVisualStyleBackColor = true;
            this.btnAddFavorite.Click += new System.EventHandler(this.btnAddFavorite_Click);
            // 
            // dgvFavorites
            // 
            this.dgvFavorites.AllowUserToAddRows = false;
            this.dgvFavorites.AllowUserToDeleteRows = false;
            this.dgvFavorites.AllowUserToOrderColumns = true;
            this.dgvFavorites.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFavorites.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFavorites.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colFrom,
            this.colTo});
            this.dgvFavorites.Location = new System.Drawing.Point(20, 70);
            this.dgvFavorites.Name = "dgvFavorites";
            this.dgvFavorites.ReadOnly = true;
            this.dgvFavorites.RowHeadersVisible = false;
            this.dgvFavorites.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFavorites.Size = new System.Drawing.Size(460, 220);
            this.dgvFavorites.TabIndex = 1;
            // 
            // colFrom
            // 
            this.colFrom.HeaderText = "من العملة";
            this.colFrom.Name = "colFrom";
            this.colFrom.ReadOnly = true;
            // 
            // colTo
            // 
            this.colTo.HeaderText = "الى العملة";
            this.colTo.Name = "colTo";
            this.colTo.ReadOnly = true;
            // 
            // lblFavoritesTitle
            // 
            this.lblFavoritesTitle.AutoSize = true;
            this.lblFavoritesTitle.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFavoritesTitle.ForeColor = System.Drawing.Color.Plum;
            this.lblFavoritesTitle.Location = new System.Drawing.Point(150, 15);
            this.lblFavoritesTitle.Name = "lblFavoritesTitle";
            this.lblFavoritesTitle.Size = new System.Drawing.Size(174, 25);
            this.lblFavoritesTitle.TabIndex = 0;
            this.lblFavoritesTitle.Text = "العملات المفضلة";
            // 
            // pnlHistor
            // 
            this.pnlHistor.Controls.Add(this.lblAveragRate);
            this.pnlHistor.Controls.Add(this.lblMaxRate);
            this.pnlHistor.Controls.Add(this.lblMinRate);
            this.pnlHistor.Controls.Add(this.lblAvailableDays);
            this.pnlHistor.Controls.Add(this.chartHistor);
            this.pnlHistor.Controls.Add(this.btnAnalyze);
            this.pnlHistor.Controls.Add(this.dtpEndDate);
            this.pnlHistor.Controls.Add(this.dtpStartDate);
            this.pnlHistor.Controls.Add(this.cmbHistoryCurrency);
            this.pnlHistor.Controls.Add(this.llHistoryTitle);
            this.pnlHistor.Location = new System.Drawing.Point(241, 104);
            this.pnlHistor.Name = "pnlHistor";
            this.pnlHistor.Size = new System.Drawing.Size(500, 350);
            this.pnlHistor.TabIndex = 4;
            this.pnlHistor.Visible = false;
            this.pnlHistor.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlHistor_Paint);
            // 
            // lblAveragRate
            // 
            this.lblAveragRate.Location = new System.Drawing.Point(412, 316);
            this.lblAveragRate.Name = "lblAveragRate";
            this.lblAveragRate.Size = new System.Drawing.Size(97, 30);
            this.lblAveragRate.TabIndex = 9;
            this.lblAveragRate.Text = "0.0000:متوسط السعر";
            // 
            // lblMaxRate
            // 
            this.lblMaxRate.Location = new System.Drawing.Point(404, 290);
            this.lblMaxRate.Name = "lblMaxRate";
            this.lblMaxRate.Size = new System.Drawing.Size(96, 30);
            this.lblMaxRate.TabIndex = 8;
            this.lblMaxRate.Text = "0.0000:اعلى سعر ";
            this.lblMaxRate.Click += new System.EventHandler(this.lblMaxRate_Click);
            // 
            // lblMinRate
            // 
            this.lblMinRate.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMinRate.Location = new System.Drawing.Point(407, 260);
            this.lblMinRate.Name = "lblMinRate";
            this.lblMinRate.Size = new System.Drawing.Size(90, 30);
            this.lblMinRate.TabIndex = 7;
            this.lblMinRate.Text = "0.0000 :اقل سعر ";
            this.lblMinRate.Click += new System.EventHandler(this.lblMinRate_Click);
            // 
            // lblAvailableDays
            // 
            this.lblAvailableDays.Location = new System.Drawing.Point(421, 229);
            this.lblAvailableDays.Name = "lblAvailableDays";
            this.lblAvailableDays.Size = new System.Drawing.Size(70, 30);
            this.lblAvailableDays.TabIndex = 6;
            this.lblAvailableDays.Text = " 0 : عدد الايام";
            this.lblAvailableDays.Click += new System.EventHandler(this.lblAvailableDays_Click);
            // 
            // chartHistor
            // 
            chartArea6.Name = "ChartArea1";
            this.chartHistor.ChartAreas.Add(chartArea6);
            legend6.Name = "Legend1";
            this.chartHistor.Legends.Add(legend6);
            this.chartHistor.Location = new System.Drawing.Point(3, 215);
            this.chartHistor.Name = "chartHistor";
            series6.ChartArea = "ChartArea1";
            series6.Legend = "Legend1";
            series6.Name = "Series1";
            this.chartHistor.Series.Add(series6);
            this.chartHistor.Size = new System.Drawing.Size(400, 120);
            this.chartHistor.TabIndex = 5;
            this.chartHistor.Text = "chart1";
            this.chartHistor.Click += new System.EventHandler(this.chartHistor_Click);
            // 
            // btnAnalyze
            // 
            this.btnAnalyze.Location = new System.Drawing.Point(183, 164);
            this.btnAnalyze.Name = "btnAnalyze";
            this.btnAnalyze.Size = new System.Drawing.Size(140, 35);
            this.btnAnalyze.TabIndex = 4;
            this.btnAnalyze.Text = "عرض التحليل";
            this.btnAnalyze.UseVisualStyleBackColor = true;
            this.btnAnalyze.Click += new System.EventHandler(this.btnAnalyze_Click);
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEndDate.Location = new System.Drawing.Point(260, 125);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(200, 20);
            this.dtpEndDate.TabIndex = 3;
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStartDate.Location = new System.Drawing.Point(30, 125);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(200, 20);
            this.dtpStartDate.TabIndex = 2;
            // 
            // cmbHistoryCurrency
            // 
            this.cmbHistoryCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHistoryCurrency.FormattingEnabled = true;
            this.cmbHistoryCurrency.Location = new System.Drawing.Point(150, 70);
            this.cmbHistoryCurrency.Name = "cmbHistoryCurrency";
            this.cmbHistoryCurrency.Size = new System.Drawing.Size(200, 21);
            this.cmbHistoryCurrency.TabIndex = 1;
            // 
            // llHistoryTitle
            // 
            this.llHistoryTitle.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.llHistoryTitle.ForeColor = System.Drawing.Color.Plum;
            this.llHistoryTitle.Location = new System.Drawing.Point(150, 15);
            this.llHistoryTitle.Name = "llHistoryTitle";
            this.llHistoryTitle.Size = new System.Drawing.Size(200, 40);
            this.llHistoryTitle.TabIndex = 0;
            this.llHistoryTitle.Text = "التحليل التاريخي";
            this.llHistoryTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // MinForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1006, 711);
            this.Controls.Add(this.pnlHistor);
            this.Controls.Add(this.pnlFavorites);
            this.Controls.Add(this.pnlRates);
            this.Controls.Add(this.pnlConverter);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlsidebar);
            this.Name = "MinForm";
            this.Text = "نظام تحويل العملات";
            this.Load += new System.EventHandler(this.MinForm_Load);
            this.pnlsidebar.ResumeLayout(false);
            this.pnlConverter.ResumeLayout(false);
            this.pnlConverter.PerformLayout();
            this.pnlRates.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRates)).EndInit();
            this.pnlFavorites.ResumeLayout(false);
            this.pnlFavorites.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFavorites)).EndInit();
            this.pnlHistor.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartHistor)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlsidebar;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnConverter;
        private System.Windows.Forms.Button btnFavorites;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnHistory;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Panel pnlConverter;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.ComboBox cmbFromCurrency;
        private System.Windows.Forms.ComboBox cmbToCurrency;
        private System.Windows.Forms.Button btnSwap;
        private System.Windows.Forms.Button btnConvert;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.Panel pnlRates;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvRates;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCurrency;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRate;
        private System.Windows.Forms.Label lblRatesDate;
        private System.Windows.Forms.Label lblCurrencyCount;
        private System.Windows.Forms.Button btnImportRates;
        private System.Windows.Forms.Panel pnlFavorites;
        private System.Windows.Forms.Label lblFavoritesTitle;
        private System.Windows.Forms.DataGridView dgvFavorites;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFrom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTo;
        private System.Windows.Forms.Button btnAddFavorite;
        private System.Windows.Forms.Button btnRemoveFavorite;
        private System.Windows.Forms.Panel pnlHistor;
        private System.Windows.Forms.Label llHistoryTitle;
        private System.Windows.Forms.ComboBox cmbHistoryCurrency;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartHistor;
        private System.Windows.Forms.Button btnAnalyze;
        private System.Windows.Forms.Label lblAvailableDays;
        private System.Windows.Forms.Label lblMinRate;
        private System.Windows.Forms.Label lblMaxRate;
        private System.Windows.Forms.Label lblAveragRate;
        private System.Windows.Forms.Button btnRates;
    }
}