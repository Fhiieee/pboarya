namespace ArbayFarmWinForms.Forms
{
    partial class FormDashboard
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
            panel1 = new Panel();
            label1 = new Label();
            panel2 = new Panel();
            label2 = new Label();
            lblNamaUser = new Label();
            lblRole = new Label();
            label4 = new Label();
            btnMenuDashboard = new Button();
            btnMenuProduk = new Button();
            btnMenuTransaksi = new Button();
            btnMenuPelanggan = new Button();
            btnMenuLaporan = new Button();
            btnLogout = new Button();
            label5 = new Label();
            label3 = new Label();
            panel3 = new Panel();
            label7 = new Label();
            lblOmzetHariIni = new Label();
            panel4 = new Panel();
            label6 = new Label();
            lblTotalTransaksi = new Label();
            panel5 = new Panel();
            label9 = new Label();
            lblStok = new Label();
            label8 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.ForestGreen;
            panel1.Controls.Add(btnLogout);
            panel1.Controls.Add(btnMenuLaporan);
            panel1.Controls.Add(btnMenuPelanggan);
            panel1.Controls.Add(btnMenuTransaksi);
            panel1.Controls.Add(btnMenuProduk);
            panel1.Controls.Add(btnMenuDashboard);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(0, -1);
            panel1.Name = "panel1";
            panel1.Size = new Size(308, 682);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Open Sans ExtraBold", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.MintCream;
            label1.Location = new Point(12, 30);
            label1.Name = "label1";
            label1.Size = new Size(197, 39);
            label1.TabIndex = 1;
            label1.Text = "ARBAY FARM";
            // 
            // panel2
            // 
            panel2.BackColor = Color.DarkGreen;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(lblRole);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(lblNamaUser);
            panel2.Controls.Add(label2);
            panel2.Location = new Point(12, 92);
            panel2.Name = "panel2";
            panel2.Size = new Size(285, 82);
            panel2.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Open Sans", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.MintCream;
            label2.Location = new Point(16, 18);
            label2.Name = "label2";
            label2.Size = new Size(52, 23);
            label2.TabIndex = 1;
            label2.Text = "Halo,";
            // 
            // lblNamaUser
            // 
            lblNamaUser.AutoSize = true;
            lblNamaUser.Font = new Font("Open Sans", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNamaUser.ForeColor = Color.MintCream;
            lblNamaUser.Location = new Point(74, 18);
            lblNamaUser.Name = "lblNamaUser";
            lblNamaUser.Size = new Size(63, 23);
            lblNamaUser.TabIndex = 2;
            lblNamaUser.Text = "Admin";
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Font = new Font("Open Sans SemiBold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRole.ForeColor = Color.MintCream;
            lblRole.Location = new Point(74, 41);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(98, 19);
            lblRole.TabIndex = 4;
            lblRole.Text = "Administrator";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Open Sans SemiBold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.MintCream;
            label4.Location = new Point(16, 41);
            label4.Name = "label4";
            label4.Size = new Size(53, 19);
            label4.TabIndex = 3;
            label4.Text = "Peran :";
            // 
            // btnMenuDashboard
            // 
            btnMenuDashboard.FlatAppearance.BorderSize = 0;
            btnMenuDashboard.FlatStyle = FlatStyle.Flat;
            btnMenuDashboard.Font = new Font("Open Sans", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMenuDashboard.ForeColor = Color.MintCream;
            btnMenuDashboard.Location = new Point(12, 200);
            btnMenuDashboard.Name = "btnMenuDashboard";
            btnMenuDashboard.Size = new Size(285, 47);
            btnMenuDashboard.TabIndex = 1;
            btnMenuDashboard.Text = "Dashboard";
            btnMenuDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuDashboard.UseMnemonic = false;
            btnMenuDashboard.UseVisualStyleBackColor = false;
            // 
            // btnMenuProduk
            // 
            btnMenuProduk.FlatAppearance.BorderSize = 0;
            btnMenuProduk.FlatStyle = FlatStyle.Flat;
            btnMenuProduk.Font = new Font("Open Sans", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMenuProduk.ForeColor = Color.MintCream;
            btnMenuProduk.Location = new Point(12, 253);
            btnMenuProduk.Name = "btnMenuProduk";
            btnMenuProduk.Size = new Size(285, 47);
            btnMenuProduk.TabIndex = 3;
            btnMenuProduk.Text = "Data Poduk";
            btnMenuProduk.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuProduk.UseMnemonic = false;
            btnMenuProduk.UseVisualStyleBackColor = false;
            // 
            // btnMenuTransaksi
            // 
            btnMenuTransaksi.FlatAppearance.BorderSize = 0;
            btnMenuTransaksi.FlatStyle = FlatStyle.Flat;
            btnMenuTransaksi.Font = new Font("Open Sans", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMenuTransaksi.ForeColor = Color.MintCream;
            btnMenuTransaksi.Location = new Point(12, 306);
            btnMenuTransaksi.Name = "btnMenuTransaksi";
            btnMenuTransaksi.Size = new Size(285, 47);
            btnMenuTransaksi.TabIndex = 4;
            btnMenuTransaksi.Text = "Transaksi Penjualan";
            btnMenuTransaksi.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuTransaksi.UseMnemonic = false;
            btnMenuTransaksi.UseVisualStyleBackColor = false;
            // 
            // btnMenuPelanggan
            // 
            btnMenuPelanggan.FlatAppearance.BorderSize = 0;
            btnMenuPelanggan.FlatStyle = FlatStyle.Flat;
            btnMenuPelanggan.Font = new Font("Open Sans", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMenuPelanggan.ForeColor = Color.MintCream;
            btnMenuPelanggan.Location = new Point(12, 359);
            btnMenuPelanggan.Name = "btnMenuPelanggan";
            btnMenuPelanggan.Size = new Size(285, 47);
            btnMenuPelanggan.TabIndex = 5;
            btnMenuPelanggan.Text = "Data Pelanggan";
            btnMenuPelanggan.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuPelanggan.UseMnemonic = false;
            btnMenuPelanggan.UseVisualStyleBackColor = false;
            // 
            // btnMenuLaporan
            // 
            btnMenuLaporan.FlatAppearance.BorderSize = 0;
            btnMenuLaporan.FlatStyle = FlatStyle.Flat;
            btnMenuLaporan.Font = new Font("Open Sans", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMenuLaporan.ForeColor = Color.MintCream;
            btnMenuLaporan.Location = new Point(12, 412);
            btnMenuLaporan.Name = "btnMenuLaporan";
            btnMenuLaporan.Size = new Size(285, 47);
            btnMenuLaporan.TabIndex = 6;
            btnMenuLaporan.Text = "Laporan Penjualan";
            btnMenuLaporan.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuLaporan.UseMnemonic = false;
            btnMenuLaporan.UseVisualStyleBackColor = false;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.Red;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Open Sans", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.MintCream;
            btnLogout.Location = new Point(12, 546);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(285, 47);
            btnLogout.TabIndex = 7;
            btnLogout.Text = "Keluar";
            btnLogout.UseMnemonic = false;
            btnLogout.UseVisualStyleBackColor = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(364, 81);
            label5.Name = "label5";
            label5.Size = new Size(0, 15);
            label5.TabIndex = 9;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Open Sans ExtraBold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DarkGreen;
            label3.Location = new Point(327, 33);
            label3.Name = "label3";
            label3.Size = new Size(395, 35);
            label3.TabIndex = 8;
            label3.Text = "Ringkasan Operasional Hari Ini";
            label3.Click += label3_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.MintCream;
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(label7);
            panel3.Controls.Add(lblOmzetHariIni);
            panel3.Location = new Point(327, 91);
            panel3.Name = "panel3";
            panel3.Size = new Size(285, 82);
            panel3.TabIndex = 5;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Open Sans", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.DarkGreen;
            label7.Location = new Point(24, 12);
            label7.Name = "label7";
            label7.Size = new Size(126, 23);
            label7.TabIndex = 3;
            label7.Text = "Omzet Hari Ini";
            label7.Click += label7_Click;
            // 
            // lblOmzetHariIni
            // 
            lblOmzetHariIni.AutoSize = true;
            lblOmzetHariIni.Font = new Font("Open Sans", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOmzetHariIni.ForeColor = Color.DarkGreen;
            lblOmzetHariIni.Location = new Point(24, 35);
            lblOmzetHariIni.Name = "lblOmzetHariIni";
            lblOmzetHariIni.Size = new Size(164, 35);
            lblOmzetHariIni.TabIndex = 1;
            lblOmzetHariIni.Text = "Rp 1.450.000";
            // 
            // panel4
            // 
            panel4.BackColor = Color.MintCream;
            panel4.BorderStyle = BorderStyle.FixedSingle;
            panel4.Controls.Add(label6);
            panel4.Controls.Add(lblTotalTransaksi);
            panel4.Location = new Point(645, 91);
            panel4.Name = "panel4";
            panel4.Size = new Size(285, 82);
            panel4.TabIndex = 6;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Open Sans", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.DarkGreen;
            label6.Location = new Point(24, 12);
            label6.Name = "label6";
            label6.Size = new Size(133, 23);
            label6.TabIndex = 3;
            label6.Text = "Total Transaksi";
            // 
            // lblTotalTransaksi
            // 
            lblTotalTransaksi.AutoSize = true;
            lblTotalTransaksi.Font = new Font("Open Sans", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalTransaksi.ForeColor = Color.DarkGreen;
            lblTotalTransaksi.Location = new Point(24, 35);
            lblTotalTransaksi.Name = "lblTotalTransaksi";
            lblTotalTransaksi.Size = new Size(164, 35);
            lblTotalTransaksi.TabIndex = 1;
            lblTotalTransaksi.Text = "18 Transaksi";
            // 
            // panel5
            // 
            panel5.BackColor = Color.MintCream;
            panel5.BorderStyle = BorderStyle.FixedSingle;
            panel5.Controls.Add(label9);
            panel5.Controls.Add(lblStok);
            panel5.Location = new Point(957, 91);
            panel5.Name = "panel5";
            panel5.Size = new Size(285, 82);
            panel5.TabIndex = 7;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Open Sans", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.DarkGreen;
            label9.Location = new Point(24, 12);
            label9.Name = "label9";
            label9.Size = new Size(82, 23);
            label9.TabIndex = 3;
            label9.Text = "Sisa Stok";
            label9.Click += label9_Click;
            // 
            // lblStok
            // 
            lblStok.AutoSize = true;
            lblStok.Font = new Font("Open Sans", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStok.ForeColor = Color.Red;
            lblStok.Location = new Point(24, 35);
            lblStok.Name = "lblStok";
            lblStok.Size = new Size(109, 35);
            lblStok.TabIndex = 1;
            lblStok.Text = "50 Butir";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Open Sans ExtraBold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.DarkGreen;
            label8.Location = new Point(327, 224);
            label8.Name = "label8";
            label8.Size = new Size(444, 35);
            label8.TabIndex = 10;
            label8.Text = "Pantauan Stok Telur Puyuh Terkini";
            // 
            // FormDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PaleGreen;
            ClientSize = new Size(1264, 681);
            MinimumSize = new Size(1080, 650);
            Controls.Add(label8);
            Controls.Add(panel5);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(label3);
            Controls.Add(label5);
            Controls.Add(panel1);
            Name = "FormDashboard";
            Text = "FormDashboard";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
            var designerRoot = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(241, 252, 242) };
            var designerSidebar = new Panel { Dock = DockStyle.Left, Width = 220, BackColor = Color.FromArgb(0, 43, 18) };
            designerSidebar.Controls.Add(new Label { Text = "ARBAY FARM POS", ForeColor = Color.White, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = new Point(14, 14), Size = new Size(190, 28) });
            designerSidebar.Controls.Add(new Label { Text = "Admin  |  Administrator", ForeColor = Color.FromArgb(190, 220, 195), Location = new Point(14, 58), Size = new Size(190, 34) });
            designerSidebar.Controls.Add(new Button { Text = "Dashboard", Location = new Point(10, 124), Size = new Size(200, 36), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = Color.FromArgb(41, 107, 60) });
            designerSidebar.Controls.Add(new Button { Text = "Data Produk", Location = new Point(10, 162), Size = new Size(200, 36), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = Color.FromArgb(0, 43, 18) });
            designerSidebar.Controls.Add(new Button { Text = "Transaksi Penjualan", Location = new Point(10, 200), Size = new Size(200, 36), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = Color.FromArgb(0, 43, 18) });
            designerSidebar.Controls.Add(new Button { Text = "Data Pelanggan", Location = new Point(10, 238), Size = new Size(200, 36), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = Color.FromArgb(0, 43, 18) });
            designerSidebar.Controls.Add(new Button { Text = "Laporan Penjualan", Location = new Point(10, 276), Size = new Size(200, 36), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = Color.FromArgb(0, 43, 18) });
            designerSidebar.Controls.Add(new Button { Text = "Keluar (F10)", Anchor = AnchorStyles.Left | AnchorStyles.Bottom, Location = new Point(10, 700), Size = new Size(200, 38), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = Color.FromArgb(0, 43, 18) });
            var designerMain = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(241, 252, 242) };
            var designerTop = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = Color.FromArgb(235, 247, 236) };
            designerTop.Controls.Add(new Label { Text = "●  Database lokal siap", ForeColor = Color.FromArgb(41, 107, 60), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), Dock = DockStyle.Left, TextAlign = ContentAlignment.MiddleLeft, Width = 260 });
            designerTop.Controls.Add(new Label { Text = "Admin   |   Administrator", ForeColor = Color.FromArgb(90, 105, 94), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), Dock = DockStyle.Right, TextAlign = ContentAlignment.MiddleRight, Width = 260 });
            var designerBody = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(20), BackColor = Color.FromArgb(241, 252, 242), ColumnCount = 1, RowCount = 3 };
            designerBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
            designerBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 120));
            designerBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            var designerHeading = new Panel { Dock = DockStyle.Fill };
            designerHeading.Controls.Add(new Label { Text = "Ringkasan Operasional", Font = new Font("Segoe UI", 19F, FontStyle.Bold), ForeColor = Color.FromArgb(0, 43, 18), Location = new Point(0, 0), Size = new Size(600, 32) });
            designerHeading.Controls.Add(new Label { Text = "Pantau penjualan dan persediaan Arbay Farm hari ini.", Font = new Font("Segoe UI", 9F), ForeColor = Color.FromArgb(90, 105, 94), Location = new Point(2, 36), Size = new Size(700, 20) });
            var designerCards = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, BackColor = Color.FromArgb(241, 252, 242) };
            designerCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            designerCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            designerCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            designerCards.Controls.Add(new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(16), Controls = { new Label { Text = "OMZET HARI INI\r\nRp 0", Dock = DockStyle.Fill, ForeColor = Color.FromArgb(41, 107, 60), Font = new Font("Segoe UI", 14F, FontStyle.Bold) } } }, 0, 0);
            designerCards.Controls.Add(new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(16), Controls = { new Label { Text = "TOTAL TRANSAKSI\r\n0 transaksi", Dock = DockStyle.Fill, ForeColor = Color.FromArgb(41, 107, 60), Font = new Font("Segoe UI", 14F, FontStyle.Bold) } } }, 1, 0);
            designerCards.Controls.Add(new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(16), Controls = { new Label { Text = "TOTAL STOK\r\n0 butir", Dock = DockStyle.Fill, ForeColor = Color.FromArgb(41, 107, 60), Font = new Font("Segoe UI", 14F, FontStyle.Bold) } } }, 2, 0);
            var designerStock = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(10) };
            designerStock.Controls.Add(new Label { Text = "Pantauan Stok Produk", Dock = DockStyle.Top, Height = 34, ForeColor = Color.FromArgb(0, 43, 18), Font = new Font("Segoe UI", 13F, FontStyle.Bold) });
            var designerGrid = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, AllowUserToAddRows = false, ReadOnly = true, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            designerGrid.Columns.Add("Nama", "NAMA PRODUK");
            designerGrid.Columns.Add("Harga", "HARGA");
            designerGrid.Columns.Add("Stok", "STOK");
            designerGrid.Columns.Add("Status", "STATUS");
            designerStock.Controls.Add(designerGrid);
            designerBody.Controls.Add(designerHeading, 0, 0);
            designerBody.Controls.Add(designerCards, 0, 1);
            designerBody.Controls.Add(designerStock, 0, 2);
            designerMain.Controls.Add(designerBody);
            designerMain.Controls.Add(designerTop);
            designerRoot.Controls.Add(designerMain);
            designerRoot.Controls.Add(designerSidebar);
            Controls.Add(designerRoot);
            _pageContent = ArbayFarmShell.Build(this, _pengguna, "Dashboard");
            BuildDashboard(_pageContent);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label label2;
        private Label label1;
        private Label lblRole;
        private Label label4;
        private Label lblNamaUser;
        private Button btnMenuDashboard;
        private Button btnLogout;
        private Button btnMenuLaporan;
        private Button btnMenuPelanggan;
        private Button btnMenuTransaksi;
        private Button btnMenuProduk;
        private Label label5;
        private Label label3;
        private Panel panel3;
        private Label label7;
        private Label lblOmzetHariIni;
        private Panel panel4;
        private Label label6;
        private Label lblTotalTransaksi;
        private Panel panel5;
        private Label label9;
        private Label lblStok;
        private Label label8;
    }
}