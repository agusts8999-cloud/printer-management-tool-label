namespace PrinterToolApp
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.groupBoxPrinters = new System.Windows.Forms.GroupBox();
            this.labelPrinterCount = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.listBoxPrinters = new System.Windows.Forms.ListBox();
            this.groupBoxPaperSizes = new System.Windows.Forms.GroupBox();
            this.labelPaperSizeCount = new System.Windows.Forms.Label();
            this.btnShowDevMode = new System.Windows.Forms.Button();
            this.btnEditPaperSize = new System.Windows.Forms.Button();
            this.listBoxPaperSizes = new System.Windows.Forms.ListBox();
            this.btnAbout = new System.Windows.Forms.Button();
            this.groupBoxTips = new System.Windows.Forms.GroupBox();
            this.txtTips = new System.Windows.Forms.TextBox();
            this.groupBoxAddPaperSize = new System.Windows.Forms.GroupBox();
            this.numHeight = new System.Windows.Forms.NumericUpDown();
            this.numWidth = new System.Windows.Forms.NumericUpDown();
            this.btnAddPaperSize = new System.Windows.Forms.Button();
            this.btnDeletePaperSize = new System.Windows.Forms.Button();
            this.chkPermanent = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtPaperName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBoxEditPaperSize = new System.Windows.Forms.GroupBox();
            this.btnCancelEdit = new System.Windows.Forms.Button();
            this.numEditHeight = new System.Windows.Forms.NumericUpDown();
            this.numEditWidth = new System.Windows.Forms.NumericUpDown();
            this.btnUpdatePaperSize = new System.Windows.Forms.Button();
            this.chkEditPermanent = new System.Windows.Forms.CheckBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtEditPaperName = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBoxTips.SuspendLayout();
            this.groupBoxPrinters.SuspendLayout();
            this.groupBoxPaperSizes.SuspendLayout();
            this.groupBoxAddPaperSize.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numHeight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWidth)).BeginInit();
            this.groupBoxEditPaperSize.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numEditHeight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numEditWidth)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBoxPrinters
            // 
            this.groupBoxPrinters.Controls.Add(this.labelPrinterCount);
            this.groupBoxPrinters.Controls.Add(this.btnRefresh);
            this.groupBoxPrinters.Controls.Add(this.listBoxPrinters);
            this.groupBoxPrinters.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxPrinters.Location = new System.Drawing.Point(16, 15);
            this.groupBoxPrinters.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBoxPrinters.Name = "groupBoxPrinters";
            this.groupBoxPrinters.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBoxPrinters.Size = new System.Drawing.Size(507, 308);
            this.groupBoxPrinters.TabIndex = 0;
            this.groupBoxPrinters.TabStop = false;
            this.groupBoxPrinters.Text = "Installed Printers";
            // 
            // labelPrinterCount
            // 
            this.labelPrinterCount.AutoSize = true;
            this.labelPrinterCount.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPrinterCount.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.labelPrinterCount.Location = new System.Drawing.Point(8, 277);
            this.labelPrinterCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelPrinterCount.Name = "labelPrinterCount";
            this.labelPrinterCount.Size = new System.Drawing.Size(112, 19);
            this.labelPrinterCount.TabIndex = 2;
            this.labelPrinterCount.Text = "Total: 0 printer(s)";
            // 
            // btnRefresh
            // 
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.Location = new System.Drawing.Point(377, 267);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(113, 33);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // listBoxPrinters
            // 
            this.listBoxPrinters.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBoxPrinters.FormattingEnabled = true;
            this.listBoxPrinters.ItemHeight = 20;
            this.listBoxPrinters.Location = new System.Drawing.Point(12, 27);
            this.listBoxPrinters.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.listBoxPrinters.Name = "listBoxPrinters";
            this.listBoxPrinters.Size = new System.Drawing.Size(477, 224);
            this.listBoxPrinters.TabIndex = 0;
            this.listBoxPrinters.SelectedIndexChanged += new System.EventHandler(this.listBoxPrinters_SelectedIndexChanged);
            // 
            // groupBoxPaperSizes
            // 
            this.groupBoxPaperSizes.Controls.Add(this.labelPaperSizeCount);
            this.groupBoxPaperSizes.Controls.Add(this.btnShowDevMode);
            this.groupBoxPaperSizes.Controls.Add(this.btnEditPaperSize);
            this.groupBoxPaperSizes.Controls.Add(this.listBoxPaperSizes);
            this.groupBoxPaperSizes.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxPaperSizes.Location = new System.Drawing.Point(16, 330);
            this.groupBoxPaperSizes.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBoxPaperSizes.Name = "groupBoxPaperSizes";
            this.groupBoxPaperSizes.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBoxPaperSizes.Size = new System.Drawing.Size(507, 345);
            this.groupBoxPaperSizes.TabIndex = 1;
            this.groupBoxPaperSizes.TabStop = false;
            this.groupBoxPaperSizes.Text = "Paper Sizes for Selected Printer";
            // 
            // labelPaperSizeCount
            // 
            this.labelPaperSizeCount.AutoSize = true;
            this.labelPaperSizeCount.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPaperSizeCount.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.labelPaperSizeCount.Location = new System.Drawing.Point(8, 314);
            this.labelPaperSizeCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelPaperSizeCount.Name = "labelPaperSizeCount";
            this.labelPaperSizeCount.Size = new System.Drawing.Size(132, 19);
            this.labelPaperSizeCount.TabIndex = 3;
            this.labelPaperSizeCount.Text = "Total: 0 paper size(s)";
            // 
            // btnShowDevMode
            // 
            this.btnShowDevMode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowDevMode.Location = new System.Drawing.Point(329, 304);
            this.btnShowDevMode.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnShowDevMode.Name = "btnShowDevMode";
            this.btnShowDevMode.Size = new System.Drawing.Size(161, 33);
            this.btnShowDevMode.TabIndex = 2;
            this.btnShowDevMode.Text = "Show DevMode";
            this.btnShowDevMode.UseVisualStyleBackColor = true;
            this.btnShowDevMode.Click += new System.EventHandler(this.btnShowDevMode_Click);
            // 
            // btnEditPaperSize
            // 
            this.btnEditPaperSize.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditPaperSize.Location = new System.Drawing.Point(169, 304);
            this.btnEditPaperSize.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnEditPaperSize.Name = "btnEditPaperSize";
            this.btnEditPaperSize.Size = new System.Drawing.Size(152, 33);
            this.btnEditPaperSize.TabIndex = 4;
            this.btnEditPaperSize.Text = "Edit Selected";
            this.btnEditPaperSize.UseVisualStyleBackColor = true;
            this.btnEditPaperSize.Click += new System.EventHandler(this.btnEditPaperSize_Click);
            // 
            // listBoxPaperSizes
            // 
            this.listBoxPaperSizes.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBoxPaperSizes.FormattingEnabled = true;
            this.listBoxPaperSizes.ItemHeight = 20;
            this.listBoxPaperSizes.Location = new System.Drawing.Point(12, 27);
            this.listBoxPaperSizes.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.listBoxPaperSizes.Name = "listBoxPaperSizes";
            this.listBoxPaperSizes.Size = new System.Drawing.Size(477, 244);
            this.listBoxPaperSizes.TabIndex = 0;
            this.listBoxPaperSizes.SelectedIndexChanged += new System.EventHandler(this.listBoxPaperSizes_SelectedIndexChanged);
            // 
            // btnAbout
            // 
            this.btnAbout.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAbout.Location = new System.Drawing.Point(863, 642);
            this.btnAbout.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAbout.Name = "btnAbout";
            this.btnAbout.Size = new System.Drawing.Size(113, 33);
            this.btnAbout.TabIndex = 10;
            this.btnAbout.Text = "About";
            this.btnAbout.UseVisualStyleBackColor = true;
            this.btnAbout.Click += new System.EventHandler(this.btnAbout_Click);
            // 
            // groupBoxTips
            // 
            this.groupBoxTips.Controls.Add(this.txtTips);
            this.groupBoxTips.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxTips.Location = new System.Drawing.Point(531, 330);
            this.groupBoxTips.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBoxTips.Name = "groupBoxTips";
            this.groupBoxTips.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBoxTips.Size = new System.Drawing.Size(445, 280);
            this.groupBoxTips.TabIndex = 11;
            this.groupBoxTips.TabStop = false;
            this.groupBoxTips.Text = "💡 Tips \u0026 Info";
            // 
            // txtTips
            // 
            this.txtTips.BackColor = System.Drawing.SystemColors.Info;
            this.txtTips.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTips.Location = new System.Drawing.Point(12, 27);
            this.txtTips.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTips.Multiline = true;
            this.txtTips.Name = "txtTips";
            this.txtTips.ReadOnly = true;
            this.txtTips.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtTips.Size = new System.Drawing.Size(421, 240);
            this.txtTips.TabIndex = 0;
            this.txtTips.TabStop = false;
            // 
            // groupBoxAddPaperSize
            // 
            this.groupBoxAddPaperSize.Controls.Add(this.numHeight);
            this.groupBoxAddPaperSize.Controls.Add(this.numWidth);
            this.groupBoxAddPaperSize.Controls.Add(this.btnAddPaperSize);
            this.groupBoxAddPaperSize.Controls.Add(this.btnDeletePaperSize);
            this.groupBoxAddPaperSize.Controls.Add(this.chkPermanent);
            this.groupBoxAddPaperSize.Controls.Add(this.label3);
            this.groupBoxAddPaperSize.Controls.Add(this.label2);
            this.groupBoxAddPaperSize.Controls.Add(this.txtPaperName);
            this.groupBoxAddPaperSize.Controls.Add(this.label1);
            this.groupBoxAddPaperSize.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxAddPaperSize.Location = new System.Drawing.Point(531, 15);
            this.groupBoxAddPaperSize.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBoxAddPaperSize.Name = "groupBoxAddPaperSize";
            this.groupBoxAddPaperSize.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBoxAddPaperSize.Size = new System.Drawing.Size(445, 308);
            this.groupBoxAddPaperSize.TabIndex = 2;
            this.groupBoxAddPaperSize.TabStop = false;
            this.groupBoxAddPaperSize.Text = "Add Custom Paper Size";
            // 
            // numHeight
            // 
            this.numHeight.DecimalPlaces = 1;
            this.numHeight.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numHeight.Location = new System.Drawing.Point(169, 137);
            this.numHeight.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.numHeight.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numHeight.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numHeight.Name = "numHeight";
            this.numHeight.Size = new System.Drawing.Size(253, 27);
            this.numHeight.TabIndex = 6;
            this.numHeight.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // numWidth
            // 
            this.numWidth.DecimalPlaces = 1;
            this.numWidth.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numWidth.Location = new System.Drawing.Point(169, 90);
            this.numWidth.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.numWidth.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numWidth.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numWidth.Name = "numWidth";
            this.numWidth.Size = new System.Drawing.Size(253, 27);
            this.numWidth.TabIndex = 5;
            this.numWidth.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // btnAddPaperSize
            // 
            this.btnAddPaperSize.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddPaperSize.Location = new System.Drawing.Point(169, 192);
            this.btnAddPaperSize.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAddPaperSize.Name = "btnAddPaperSize";
            this.btnAddPaperSize.Size = new System.Drawing.Size(253, 43);
            this.btnAddPaperSize.TabIndex = 4;
            this.btnAddPaperSize.Text = "Add Paper Size";
            this.btnAddPaperSize.UseVisualStyleBackColor = true;
            this.btnAddPaperSize.Click += new System.EventHandler(this.btnAddPaperSize_Click);
            // 
            // btnDeletePaperSize
            // 
            this.btnDeletePaperSize.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeletePaperSize.ForeColor = System.Drawing.Color.Red;
            this.btnDeletePaperSize.Location = new System.Drawing.Point(169, 242);
            this.btnDeletePaperSize.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnDeletePaperSize.Name = "btnDeletePaperSize";
            this.btnDeletePaperSize.Size = new System.Drawing.Size(253, 37);
            this.btnDeletePaperSize.TabIndex = 9;
            this.btnDeletePaperSize.Text = "Delete Paper Size";
            this.btnDeletePaperSize.UseVisualStyleBackColor = true;
            this.btnDeletePaperSize.Visible = false;
            this.btnDeletePaperSize.Click += new System.EventHandler(this.btnDeletePaperSize_Click);
            // 
            // chkPermanent
            // 
            this.chkPermanent.AutoSize = true;
            this.chkPermanent.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkPermanent.Location = new System.Drawing.Point(169, 172);
            this.chkPermanent.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chkPermanent.Name = "chkPermanent";
            this.chkPermanent.Size = new System.Drawing.Size(317, 23);
            this.chkPermanent.TabIndex = 7;
            this.chkPermanent.Text = "Simpan permanen ke registry (Admin required)";
            this.chkPermanent.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(20, 139);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(97, 20);
            this.label3.TabIndex = 3;
            this.label3.Text = "Height (mm):";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(20, 92);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "Width (mm):";
            // 
            // txtPaperName
            // 
            this.txtPaperName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPaperName.Location = new System.Drawing.Point(169, 43);
            this.txtPaperName.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtPaperName.Name = "txtPaperName";
            this.txtPaperName.Size = new System.Drawing.Size(252, 27);
            this.txtPaperName.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(20, 47);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(93, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Paper Name:";
            // 
            // groupBoxEditPaperSize
            // 
            this.groupBoxEditPaperSize.Controls.Add(this.btnCancelEdit);
            this.groupBoxEditPaperSize.Controls.Add(this.numEditHeight);
            this.groupBoxEditPaperSize.Controls.Add(this.numEditWidth);
            this.groupBoxEditPaperSize.Controls.Add(this.btnUpdatePaperSize);
            this.groupBoxEditPaperSize.Controls.Add(this.chkEditPermanent);
            this.groupBoxEditPaperSize.Controls.Add(this.label4);
            this.groupBoxEditPaperSize.Controls.Add(this.label5);
            this.groupBoxEditPaperSize.Controls.Add(this.txtEditPaperName);
            this.groupBoxEditPaperSize.Controls.Add(this.label6);
            this.groupBoxEditPaperSize.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxEditPaperSize.Location = new System.Drawing.Point(531, 15);
            this.groupBoxEditPaperSize.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBoxEditPaperSize.Name = "groupBoxEditPaperSize";
            this.groupBoxEditPaperSize.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBoxEditPaperSize.Size = new System.Drawing.Size(445, 308);
            this.groupBoxEditPaperSize.TabIndex = 3;
            this.groupBoxEditPaperSize.TabStop = false;
            this.groupBoxEditPaperSize.Text = "Edit Paper Size";
            this.groupBoxEditPaperSize.Visible = false;
            // 
            // btnCancelEdit
            // 
            this.btnCancelEdit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelEdit.Location = new System.Drawing.Point(169, 242);
            this.btnCancelEdit.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCancelEdit.Name = "btnCancelEdit";
            this.btnCancelEdit.Size = new System.Drawing.Size(253, 37);
            this.btnCancelEdit.TabIndex = 7;
            this.btnCancelEdit.Text = "Cancel";
            this.btnCancelEdit.UseVisualStyleBackColor = true;
            this.btnCancelEdit.Click += new System.EventHandler(this.btnCancelEdit_Click);
            // 
            // numEditHeight
            // 
            this.numEditHeight.DecimalPlaces = 1;
            this.numEditHeight.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numEditHeight.Location = new System.Drawing.Point(169, 137);
            this.numEditHeight.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.numEditHeight.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numEditHeight.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numEditHeight.Name = "numEditHeight";
            this.numEditHeight.Size = new System.Drawing.Size(253, 27);
            this.numEditHeight.TabIndex = 6;
            this.numEditHeight.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // numEditWidth
            // 
            this.numEditWidth.DecimalPlaces = 1;
            this.numEditWidth.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numEditWidth.Location = new System.Drawing.Point(169, 90);
            this.numEditWidth.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.numEditWidth.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numEditWidth.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numEditWidth.Name = "numEditWidth";
            this.numEditWidth.Size = new System.Drawing.Size(253, 27);
            this.numEditWidth.TabIndex = 5;
            this.numEditWidth.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // btnUpdatePaperSize
            // 
            this.btnUpdatePaperSize.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdatePaperSize.Location = new System.Drawing.Point(169, 192);
            this.btnUpdatePaperSize.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnUpdatePaperSize.Name = "btnUpdatePaperSize";
            this.btnUpdatePaperSize.Size = new System.Drawing.Size(253, 43);
            this.btnUpdatePaperSize.TabIndex = 4;
            this.btnUpdatePaperSize.Text = "Update Paper Size";
            this.btnUpdatePaperSize.UseVisualStyleBackColor = true;
            this.btnUpdatePaperSize.Click += new System.EventHandler(this.btnUpdatePaperSize_Click);
            // 
            // chkEditPermanent
            // 
            this.chkEditPermanent.AutoSize = true;
            this.chkEditPermanent.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkEditPermanent.Location = new System.Drawing.Point(169, 172);
            this.chkEditPermanent.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chkEditPermanent.Name = "chkEditPermanent";
            this.chkEditPermanent.Size = new System.Drawing.Size(317, 23);
            this.chkEditPermanent.TabIndex = 8;
            this.chkEditPermanent.Text = "Simpan permanen ke registry (Admin required)";
            this.chkEditPermanent.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(20, 139);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(97, 20);
            this.label4.TabIndex = 3;
            this.label4.Text = "Height (mm):";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(20, 92);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(92, 20);
            this.label5.TabIndex = 2;
            this.label5.Text = "Width (mm):";
            // 
            // txtEditPaperName
            // 
            this.txtEditPaperName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEditPaperName.Location = new System.Drawing.Point(169, 43);
            this.txtEditPaperName.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtEditPaperName.Name = "txtEditPaperName";
            this.txtEditPaperName.ReadOnly = true;
            this.txtEditPaperName.Size = new System.Drawing.Size(252, 27);
            this.txtEditPaperName.TabIndex = 1;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(20, 47);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(93, 20);
            this.label6.TabIndex = 0;
            this.label6.Text = "Paper Name:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(992, 690);
            this.Controls.Add(this.btnAbout);
            this.Controls.Add(this.groupBoxTips);
            this.Controls.Add(this.groupBoxEditPaperSize);
            this.Controls.Add(this.groupBoxAddPaperSize);
            this.Controls.Add(this.groupBoxPaperSizes);
            this.Controls.Add(this.groupBoxPrinters);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Printer Management Tool - Detect Printers & Add Paper Sizes";
            this.groupBoxTips.ResumeLayout(false);
            this.groupBoxTips.PerformLayout();
            this.groupBoxPrinters.ResumeLayout(false);
            this.groupBoxPrinters.PerformLayout();
            this.groupBoxPaperSizes.ResumeLayout(false);
            this.groupBoxPaperSizes.PerformLayout();
            this.groupBoxAddPaperSize.ResumeLayout(false);
            this.groupBoxAddPaperSize.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numHeight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWidth)).EndInit();
            this.groupBoxEditPaperSize.ResumeLayout(false);
            this.groupBoxEditPaperSize.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numEditHeight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numEditWidth)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxPrinters;
        private System.Windows.Forms.ListBox listBoxPrinters;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.GroupBox groupBoxPaperSizes;
        private System.Windows.Forms.ListBox listBoxPaperSizes;
        private System.Windows.Forms.GroupBox groupBoxAddPaperSize;
        private System.Windows.Forms.TextBox txtPaperName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnAddPaperSize;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown numWidth;
        private System.Windows.Forms.NumericUpDown numHeight;
        private System.Windows.Forms.Label labelPrinterCount;
        private System.Windows.Forms.Label labelPaperSizeCount;
        private System.Windows.Forms.Button btnShowDevMode;
        private System.Windows.Forms.Button btnAbout;
        private System.Windows.Forms.Button btnEditPaperSize;
        private System.Windows.Forms.GroupBox groupBoxEditPaperSize;
        private System.Windows.Forms.NumericUpDown numEditHeight;
        private System.Windows.Forms.NumericUpDown numEditWidth;
        private System.Windows.Forms.Button btnUpdatePaperSize;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtEditPaperName;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnCancelEdit;
        private System.Windows.Forms.CheckBox chkPermanent;
        private System.Windows.Forms.CheckBox chkEditPermanent;
        private System.Windows.Forms.Button btnDeletePaperSize;
        private System.Windows.Forms.GroupBox groupBoxTips;
        private System.Windows.Forms.TextBox txtTips;
    }
}
