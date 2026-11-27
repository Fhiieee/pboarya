namespace ArbayFarmWinForms.Forms
{
    partial class FormLaporan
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
            components = new System.ComponentModel.Container();
            var designerRoot = new Panel();
            var designerSidebar = new Panel();
            var designerMain = new Panel();
            var designerTop = new Panel();
            var designerBody = new TableLayoutPanel();
            var designerHeading = new Panel();
            var designerFilters = new FlowLayoutPanel();
            var designerReport = new Panel();
            var designerGrid = new DataGridView();

            SuspendLayout();
            designerRoot.Dock = DockStyle.Fill;
            designerRoot.BackColor = Color.FromArgb(241, 252, 242);
            designerSidebar.Dock = DockStyle.Left;
            designerSidebar.Width = 220;
            designerSidebar.BackColor = Color.FromArgb(0, 43, 18);
            designerSidebar.Controls.Add(new Label { Text = "ARBAY FARM POS", ForeColor = Color.White, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = new Point(14, 14), Size = new Size(190, 28) });
            designerSidebar.Controls.Add(new Label { Text = "Admin  |  Administrator", ForeColor = Color.FromArgb(190, 220, 195), Location = new Point(14, 58), Size = new Size(190, 34) });
            designerSidebar.Controls.Add(new Button { Text = "Dashboard", Location = new Point(10, 124), Size = new Size(200, 36), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = Color.FromArgb(0, 43, 18) });
            designerSidebar.Controls.Add(new Button { Text = "Data Produk", Location = new Point(10, 162), Size = new Size(200, 36), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = Color.FromArgb(0, 43, 18) });
            designerSidebar.Controls.Add(new Button { Text = "Transaksi Penjualan", Location = new Point(10, 200), Size = new Size(200, 36), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = Color.FromArgb(0, 43, 18) });
            designerSidebar.Controls.Add(new Button { Text = "Data Pelanggan", Location = new Point(10, 238), Size = new Size(200, 36), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = Color.FromArgb(0, 43, 18) });
            designerSidebar.Controls.Add(new Button { Text = "Laporan Penjualan", Location = new Point(10, 276), Size = new Size(200, 36), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = Color.FromArgb(41, 107, 60) });
            designerSidebar.Controls.Add(new Button { Text = "Keluar (F10)", Anchor = AnchorStyles.Left | AnchorStyles.Bottom, Location = new Point(10, 700), Size = new Size(200, 38), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = Color.FromArgb(0, 43, 18) });
            designerMain.Dock = DockStyle.Fill;
            designerMain.BackColor = Color.FromArgb(241, 252, 242);
            designerTop.Dock = DockStyle.Top;
            designerTop.Height = 44;
            designerTop.BackColor = Color.FromArgb(235, 247, 236);
            designerTop.Controls.Add(new Label { Text = "●  Database lokal siap", ForeColor = Color.FromArgb(41, 107, 60), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), Dock = DockStyle.Left, TextAlign = ContentAlignment.MiddleLeft, Width = 260 });
            designerTop.Controls.Add(new Label { Text = "Admin   |   Administrator", ForeColor = Color.FromArgb(90, 105, 94), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), Dock = DockStyle.Right, TextAlign = ContentAlignment.MiddleRight, Width = 260 });
            designerBody.Dock = DockStyle.Fill;
            designerBody.Padding = new Padding(20);
            designerBody.RowCount = 3;
            designerBody.ColumnCount = 1;
            designerBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
            designerBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            designerBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            designerHeading.Dock = DockStyle.Fill;
            designerHeading.Controls.Add(new Label { Text = "Laporan Penjualan", Font = new Font("Segoe UI", 19F, FontStyle.Bold), ForeColor = Color.FromArgb(0, 43, 18), Location = new Point(0, 0), Size = new Size(600, 32) });
            designerHeading.Controls.Add(new Label { Text = "Tinjau transaksi berdasarkan periode harian atau bulanan.", Font = new Font("Segoe UI", 9F), ForeColor = Color.FromArgb(90, 105, 94), Location = new Point(2, 36), Size = new Size(700, 20) });
            designerFilters.Dock = DockStyle.Fill;
            designerFilters.BackColor = Color.White;
            designerFilters.Padding = new Padding(12, 12, 12, 8);
            designerFilters.WrapContents = false;
            designerFilters.Controls.Add(new Label { Text = "Periode:", Width = 60, Height = 28, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.FromArgb(90, 105, 94), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) });
            designerFilters.Controls.Add(new ComboBox { Width = 150, Height = 28, DropDownStyle = ComboBoxStyle.DropDownList, Items = { "Harian", "Bulanan" }, SelectedIndex = 0 });
            designerFilters.Controls.Add(new DateTimePicker { Width = 190, Height = 28, Format = DateTimePickerFormat.Short });
            designerFilters.Controls.Add(new Button { Text = "Tampilkan Laporan", Width = 150, Height = 30, BackColor = Color.FromArgb(0, 43, 18), ForeColor = Color.White, FlatStyle = FlatStyle.Flat });
            designerFilters.Controls.Add(new Label { Text = "0 transaksi  ·  Total penjualan: Rp 0", Width = 270, Height = 30, TextAlign = ContentAlignment.MiddleRight, ForeColor = Color.FromArgb(41, 107, 60), Font = new Font("Segoe UI", 10F, FontStyle.Bold) });
            designerReport.Dock = DockStyle.Fill;
            designerReport.BackColor = Color.White;
            designerReport.Padding = new Padding(10);
            designerGrid.Dock = DockStyle.Fill;
            designerGrid.BackgroundColor = Color.White;
            designerGrid.BorderStyle = BorderStyle.None;
            designerGrid.AllowUserToAddRows = false;
            designerGrid.ReadOnly = true;
            designerGrid.RowHeadersVisible = false;
            designerGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            designerGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            designerGrid.Columns.Add("NomorTransaksi", "NO. TRANSAKSI");
            designerGrid.Columns.Add("Tanggal", "TANGGAL");
            designerGrid.Columns.Add("Pelanggan", "PELANGGAN");
            designerGrid.Columns.Add("Kasir", "KASIR");
            designerGrid.Columns.Add("Total", "TOTAL");
            designerReport.Controls.Add(designerGrid);
            designerBody.Controls.Add(designerHeading, 0, 0);
            designerBody.Controls.Add(designerFilters, 0, 1);
            designerBody.Controls.Add(designerReport, 0, 2);
            designerMain.Controls.Add(designerBody);
            designerMain.Controls.Add(designerTop);
            designerRoot.Controls.Add(designerMain);
            designerRoot.Controls.Add(designerSidebar);
            Controls.Add(designerRoot);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(241, 252, 242);
            ClientSize = new Size(1264, 681);
            MinimumSize = new Size(1080, 650);
            Name = "FormLaporan";
            Text = "Laporan Penjualan - Arbay Farm POS";
            ResumeLayout(false);
            _pageContent = ArbayFarmShell.Build(this, _pengguna, "Laporan");
            BuildView(_pageContent);
        }

        #endregion
    }
}