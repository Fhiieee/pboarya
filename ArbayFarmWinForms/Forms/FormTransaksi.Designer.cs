namespace ArbayFarmWinForms.Forms
{
    partial class FormTransaksi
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
            designerRoot = new Panel();
            designerMain = new Panel();
            designerBody = new TableLayoutPanel();
            designerHeading = new Panel();
            designerTitle = new Label();
            designerSubtitle = new Label();
            designerFilters = new Panel();
            designerAdd = new Button();
            designerStatus = new Label();
            designerBasket = new Panel();
            designerGrid = new DataGridView();
            designerFooter = new Panel();
            designerTotal = new Label();
            designerSave = new Button();
            designerTop = new Panel();
            designerSidebar = new Panel();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            designerRoot.SuspendLayout();
            designerMain.SuspendLayout();
            designerBody.SuspendLayout();
            designerHeading.SuspendLayout();
            designerFilters.SuspendLayout();
            designerBasket.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)designerGrid).BeginInit();
            designerFooter.SuspendLayout();
            SuspendLayout();
            // 
            // designerRoot
            // 
            designerRoot.BackColor = Color.FromArgb(241, 252, 242);
            designerRoot.Controls.Add(designerMain);
            designerRoot.Controls.Add(designerSidebar);
            designerRoot.Dock = DockStyle.Fill;
            designerRoot.Location = new Point(0, 0);
            designerRoot.Name = "designerRoot";
            designerRoot.Size = new Size(1264, 681);
            designerRoot.TabIndex = 0;
            // 
            // designerMain
            // 
            designerMain.BackColor = Color.FromArgb(241, 252, 242);
            designerMain.Controls.Add(designerBody);
            designerMain.Controls.Add(designerTop);
            designerMain.Dock = DockStyle.Fill;
            designerMain.Location = new Point(193, 0);
            designerMain.Name = "designerMain";
            designerMain.Size = new Size(1071, 681);
            designerMain.TabIndex = 0;
            // 
            // designerBody
            // 
            designerBody.ColumnCount = 1;
            designerBody.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            designerBody.Controls.Add(designerHeading, 0, 0);
            designerBody.Controls.Add(designerFilters, 0, 1);
            designerBody.Controls.Add(designerBasket, 0, 2);
            designerBody.Dock = DockStyle.Fill;
            designerBody.Location = new Point(0, 44);
            designerBody.Name = "designerBody";
            designerBody.Padding = new Padding(20);
            designerBody.RowCount = 3;
            designerBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
            designerBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 112F));
            designerBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            designerBody.Size = new Size(1071, 637);
            designerBody.TabIndex = 0;
            // 
            // designerHeading
            // 
            designerHeading.Controls.Add(designerTitle);
            designerHeading.Controls.Add(designerSubtitle);
            designerHeading.Location = new Point(23, 23);
            designerHeading.Name = "designerHeading";
            designerHeading.Size = new Size(360, 62);
            designerHeading.TabIndex = 0;
            // 
            // designerTitle
            // 
            designerTitle.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            designerTitle.ForeColor = Color.FromArgb(0, 43, 18);
            designerTitle.Location = new Point(0, -11);
            designerTitle.Name = "designerTitle";
            designerTitle.Size = new Size(600, 47);
            designerTitle.TabIndex = 0;
            designerTitle.Text = "Transaksi Penjualan";
            // 
            // designerSubtitle
            // 
            designerSubtitle.Font = new Font("Segoe UI", 9F);
            designerSubtitle.ForeColor = Color.FromArgb(90, 105, 94);
            designerSubtitle.Location = new Point(2, 36);
            designerSubtitle.Name = "designerSubtitle";
            designerSubtitle.Size = new Size(600, 20);
            designerSubtitle.TabIndex = 1;
            designerSubtitle.Text = "Pilih produk, atur jumlah, lalu simpan transaksi.";
            // 
            // designerFilters
            // 
            designerFilters.BackColor = Color.White;
            designerFilters.Controls.Add(designerAdd);
            designerFilters.Controls.Add(designerStatus);
            designerFilters.Dock = DockStyle.Fill;
            designerFilters.Location = new Point(23, 91);
            designerFilters.Name = "designerFilters";
            designerFilters.Size = new Size(1025, 106);
            designerFilters.TabIndex = 1;
            // 
            // designerAdd
            // 
            designerAdd.BackColor = Color.FromArgb(41, 107, 60);
            designerAdd.FlatStyle = FlatStyle.Flat;
            designerAdd.ForeColor = Color.White;
            designerAdd.Location = new Point(628, 32);
            designerAdd.Name = "designerAdd";
            designerAdd.Size = new Size(170, 34);
            designerAdd.TabIndex = 6;
            designerAdd.Text = "Tambah ke Keranjang";
            designerAdd.UseVisualStyleBackColor = false;
            // 
            // designerStatus
            // 
            designerStatus.ForeColor = Color.FromArgb(90, 105, 94);
            designerStatus.Location = new Point(12, 72);
            designerStatus.Name = "designerStatus";
            designerStatus.Size = new Size(720, 22);
            designerStatus.TabIndex = 7;
            designerStatus.Text = "Pilih produk untuk memulai transaksi.";
            // 
            // designerBasket
            // 
            designerBasket.BackColor = Color.White;
            designerBasket.Controls.Add(designerGrid);
            designerBasket.Controls.Add(designerFooter);
            designerBasket.Dock = DockStyle.Fill;
            designerBasket.Location = new Point(23, 203);
            designerBasket.Name = "designerBasket";
            designerBasket.Padding = new Padding(12);
            designerBasket.Size = new Size(1025, 411);
            designerBasket.TabIndex = 2;
            // 
            // designerGrid
            // 
            designerGrid.AllowUserToAddRows = false;
            designerGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            designerGrid.BackgroundColor = Color.White;
            designerGrid.BorderStyle = BorderStyle.None;
            designerGrid.ColumnHeadersHeight = 29;
            designerGrid.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4 });
            designerGrid.Dock = DockStyle.Fill;
            designerGrid.Location = new Point(12, 12);
            designerGrid.Name = "designerGrid";
            designerGrid.ReadOnly = true;
            designerGrid.RowHeadersVisible = false;
            designerGrid.RowHeadersWidth = 51;
            designerGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            designerGrid.Size = new Size(1001, 387);
            designerGrid.TabIndex = 1;
            // 
            // designerFooter
            // 
            designerFooter.Controls.Add(designerTotal);
            designerFooter.Controls.Add(designerSave);
            designerFooter.Location = new Point(0, 0);
            designerFooter.Name = "designerFooter";
            designerFooter.Size = new Size(200, 100);
            designerFooter.TabIndex = 2;
            // 
            // designerTotal
            // 
            designerTotal.Dock = DockStyle.Right;
            designerTotal.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            designerTotal.ForeColor = Color.FromArgb(41, 107, 60);
            designerTotal.Location = new Point(-100, 0);
            designerTotal.Name = "designerTotal";
            designerTotal.Size = new Size(300, 100);
            designerTotal.TabIndex = 0;
            designerTotal.Text = "TOTAL  Rp 0";
            designerTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // designerSave
            // 
            designerSave.BackColor = Color.FromArgb(0, 43, 18);
            designerSave.Dock = DockStyle.Left;
            designerSave.FlatStyle = FlatStyle.Flat;
            designerSave.ForeColor = Color.White;
            designerSave.Location = new Point(0, 0);
            designerSave.Name = "designerSave";
            designerSave.Size = new Size(180, 100);
            designerSave.TabIndex = 1;
            designerSave.Text = "Simpan Transaksi";
            designerSave.UseVisualStyleBackColor = false;
            // 
            // designerTop
            // 
            designerTop.BackColor = Color.FromArgb(235, 247, 236);
            designerTop.Dock = DockStyle.Top;
            designerTop.Location = new Point(0, 0);
            designerTop.Name = "designerTop";
            designerTop.Size = new Size(1071, 44);
            designerTop.TabIndex = 1;
            // 
            // designerSidebar
            // 
            designerSidebar.BackColor = Color.FromArgb(0, 43, 18);
            designerSidebar.Dock = DockStyle.Left;
            designerSidebar.Location = new Point(0, 0);
            designerSidebar.Name = "designerSidebar";
            designerSidebar.Size = new Size(193, 681);
            designerSidebar.TabIndex = 1;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "PRODUK";
            dataGridViewTextBoxColumn1.MinimumWidth = 6;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "JUMLAH";
            dataGridViewTextBoxColumn2.MinimumWidth = 6;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "HARGA SATUAN";
            dataGridViewTextBoxColumn3.MinimumWidth = 6;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.HeaderText = "SUBTOTAL";
            dataGridViewTextBoxColumn4.MinimumWidth = 6;
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // FormTransaksi
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(241, 252, 242);
            ClientSize = new Size(1264, 681);
            Controls.Add(designerRoot);
            MinimumSize = new Size(1080, 650);
            Name = "FormTransaksi";
            Text = "Transaksi Penjualan - Arbay Farm POS";
            designerRoot.ResumeLayout(false);
            designerMain.ResumeLayout(false);
            designerBody.ResumeLayout(false);
            designerHeading.ResumeLayout(false);
            designerFilters.ResumeLayout(false);
            designerBasket.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)designerGrid).EndInit();
            designerFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel designerRoot;
        private Panel designerMain;
        private TableLayoutPanel designerBody;
        private Panel designerHeading;
        private Label designerTitle;
        private Label designerSubtitle;
        private Panel designerFilters;
        private Button designerAdd;
        private Label designerStatus;
        private Panel designerBasket;
        private DataGridView designerGrid;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private Panel designerFooter;
        private Label designerTotal;
        private Button designerSave;
        private Panel designerTop;
        private Panel designerSidebar;
    }
}