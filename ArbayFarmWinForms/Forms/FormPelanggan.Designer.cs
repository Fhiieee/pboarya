namespace ArbayFarmWinForms.Forms
{
    partial class FormPelanggan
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
            customerContent = new Panel();
            customerLayout = new TableLayoutPanel();
            customerHeading = new Panel();
            customerSubtitle = new Label();
            customerTitle = new Label();
            customerWorkspace = new TableLayoutPanel();
            customerCatalog = new TableLayoutPanel();
            customerSearchPanel = new TableLayoutPanel();
            customerSearch = new TextBox();
            customerRefreshButton = new Button();
            customerGrid = new DataGridView();
            customerEditor = new TableLayoutPanel();
            customerFormTitle = new Label();
            customerNameField = new Panel();
            _nama = new TextBox();
            customerNameLabel = new Label();
            customerPhoneField = new Panel();
            _telepon = new TextBox();
            customerPhoneLabel = new Label();
            customerAddressField = new Panel();
            _alamat = new TextBox();
            customerAddressLabel = new Label();
            customerButtons = new TableLayoutPanel();
            customerAddButton = new Button();
            customerEditButton = new Button();
            customerDeleteButton = new Button();
            customerResetButton = new Button();
            customerStatus = new Label();
            customerContent.SuspendLayout();
            customerLayout.SuspendLayout();
            customerHeading.SuspendLayout();
            customerWorkspace.SuspendLayout();
            customerCatalog.SuspendLayout();
            customerSearchPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)customerGrid).BeginInit();
            customerEditor.SuspendLayout();
            customerNameField.SuspendLayout();
            customerPhoneField.SuspendLayout();
            customerAddressField.SuspendLayout();
            customerButtons.SuspendLayout();
            SuspendLayout();
            // 
            // customerContent
            // 
            customerContent.BackColor = Color.FromArgb(241, 252, 242);
            customerContent.Controls.Add(customerLayout);
            customerContent.Dock = DockStyle.Fill;
            customerContent.Location = new Point(0, 0);
            customerContent.Margin = new Padding(4);
            customerContent.Name = "customerContent";
            customerContent.Size = new Size(1580, 851);
            customerContent.TabIndex = 0;
            // 
            // customerLayout
            // 
            customerLayout.BackColor = Color.FromArgb(241, 252, 242);
            customerLayout.ColumnCount = 1;
            customerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            customerLayout.Controls.Add(customerHeading, 0, 0);
            customerLayout.Controls.Add(customerWorkspace, 0, 1);
            customerLayout.Dock = DockStyle.Fill;
            customerLayout.Location = new Point(0, 0);
            customerLayout.Margin = new Padding(4);
            customerLayout.Name = "customerLayout";
            customerLayout.RowCount = 2;
            customerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));
            customerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            customerLayout.Size = new Size(1580, 851);
            customerLayout.TabIndex = 0;
            // 
            // customerHeading
            // 
            customerHeading.Controls.Add(customerSubtitle);
            customerHeading.Controls.Add(customerTitle);
            customerHeading.Dock = DockStyle.Fill;
            customerHeading.Location = new Point(4, 4);
            customerHeading.Margin = new Padding(4);
            customerHeading.Name = "customerHeading";
            customerHeading.Size = new Size(1572, 82);
            customerHeading.TabIndex = 0;
            // 
            // customerSubtitle
            // 
            customerSubtitle.Dock = DockStyle.Top;
            customerSubtitle.Font = new Font("Segoe UI", 9F);
            customerSubtitle.ForeColor = Color.FromArgb(90, 105, 94);
            customerSubtitle.Location = new Point(0, 40);
            customerSubtitle.Margin = new Padding(4, 0, 4, 0);
            customerSubtitle.Name = "customerSubtitle";
            customerSubtitle.Size = new Size(1572, 30);
            customerSubtitle.TabIndex = 0;
            customerSubtitle.Text = "Kelola informasi pelanggan Arbay Farm.";
            customerSubtitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // customerTitle
            // 
            customerTitle.Dock = DockStyle.Top;
            customerTitle.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            customerTitle.ForeColor = Color.FromArgb(0, 43, 18);
            customerTitle.Location = new Point(0, 0);
            customerTitle.Margin = new Padding(4, 0, 4, 0);
            customerTitle.Name = "customerTitle";
            customerTitle.Size = new Size(1572, 40);
            customerTitle.TabIndex = 1;
            customerTitle.Text = "Data Pelanggan";
            customerTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // customerWorkspace
            // 
            customerWorkspace.BackColor = Color.White;
            customerWorkspace.ColumnCount = 2;
            customerWorkspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68F));
            customerWorkspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            customerWorkspace.Controls.Add(customerCatalog, 0, 0);
            customerWorkspace.Controls.Add(customerEditor, 1, 0);
            customerWorkspace.Dock = DockStyle.Fill;
            customerWorkspace.Location = new Point(4, 94);
            customerWorkspace.Margin = new Padding(4);
            customerWorkspace.Name = "customerWorkspace";
            customerWorkspace.Padding = new Padding(15);
            customerWorkspace.RowCount = 1;
            customerWorkspace.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            customerWorkspace.Size = new Size(1572, 753);
            customerWorkspace.TabIndex = 1;
            // 
            // customerCatalog
            // 
            customerCatalog.ColumnCount = 1;
            customerCatalog.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            customerCatalog.Controls.Add(customerSearchPanel, 0, 0);
            customerCatalog.Controls.Add(customerGrid, 0, 1);
            customerCatalog.Dock = DockStyle.Fill;
            customerCatalog.Location = new Point(19, 19);
            customerCatalog.Margin = new Padding(4);
            customerCatalog.Name = "customerCatalog";
            customerCatalog.RowCount = 2;
            customerCatalog.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
            customerCatalog.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            customerCatalog.Size = new Size(1040, 715);
            customerCatalog.TabIndex = 0;
            // 
            // customerSearchPanel
            // 
            customerSearchPanel.ColumnCount = 2;
            customerSearchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            customerSearchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 135F));
            customerSearchPanel.Controls.Add(customerSearch, 0, 0);
            customerSearchPanel.Controls.Add(customerRefreshButton, 1, 0);
            customerSearchPanel.Dock = DockStyle.Fill;
            customerSearchPanel.Location = new Point(4, 4);
            customerSearchPanel.Margin = new Padding(4);
            customerSearchPanel.Name = "customerSearchPanel";
            customerSearchPanel.Padding = new Padding(0, 0, 0, 8);
            customerSearchPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            customerSearchPanel.Size = new Size(1032, 47);
            customerSearchPanel.TabIndex = 0;
            // 
            // customerSearch
            // 
            customerSearch.BorderStyle = BorderStyle.FixedSingle;
            customerSearch.Dock = DockStyle.Fill;
            customerSearch.Font = new Font("Segoe UI", 9F);
            customerSearch.Location = new Point(4, 4);
            customerSearch.Margin = new Padding(4);
            customerSearch.Name = "customerSearch";
            customerSearch.PlaceholderText = "Cari nama, telepon, alamat...";
            customerSearch.Size = new Size(889, 27);
            customerSearch.TabIndex = 0;
            // 
            // customerRefreshButton
            // 
            customerRefreshButton.BackColor = Color.FromArgb(235, 247, 236);
            customerRefreshButton.Dock = DockStyle.Fill;
            customerRefreshButton.FlatStyle = FlatStyle.Flat;
            customerRefreshButton.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            customerRefreshButton.ForeColor = Color.FromArgb(0, 43, 18);
            customerRefreshButton.Location = new Point(901, 4);
            customerRefreshButton.Margin = new Padding(4);
            customerRefreshButton.Name = "customerRefreshButton";
            customerRefreshButton.Size = new Size(127, 31);
            customerRefreshButton.TabIndex = 1;
            customerRefreshButton.Text = "Muat ulang";
            customerRefreshButton.UseVisualStyleBackColor = false;
            // 
            // customerGrid
            // 
            customerGrid.AllowUserToAddRows = false;
            customerGrid.AllowUserToDeleteRows = false;
            customerGrid.AllowUserToResizeRows = false;
            customerGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            customerGrid.BackgroundColor = Color.White;
            customerGrid.BorderStyle = BorderStyle.None;
            customerGrid.ColumnHeadersHeight = 34;
            customerGrid.Dock = DockStyle.Fill;
            customerGrid.Location = new Point(4, 59);
            customerGrid.Margin = new Padding(4);
            customerGrid.MultiSelect = false;
            customerGrid.Name = "customerGrid";
            customerGrid.ReadOnly = true;
            customerGrid.RowHeadersVisible = false;
            customerGrid.RowHeadersWidth = 51;
            customerGrid.RowTemplate.Height = 36;
            customerGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            customerGrid.Size = new Size(1032, 652);
            customerGrid.TabIndex = 1;
            // 
            // customerEditor
            // 
            customerEditor.ColumnCount = 1;
            customerEditor.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            customerEditor.Controls.Add(customerFormTitle, 0, 0);
            customerEditor.Controls.Add(customerNameField, 0, 1);
            customerEditor.Controls.Add(customerPhoneField, 0, 2);
            customerEditor.Controls.Add(customerAddressField, 0, 3);
            customerEditor.Controls.Add(customerButtons, 0, 4);
            customerEditor.Controls.Add(customerStatus, 0, 5);
            customerEditor.Dock = DockStyle.Fill;
            customerEditor.Location = new Point(1067, 19);
            customerEditor.Margin = new Padding(4);
            customerEditor.Name = "customerEditor";
            customerEditor.Padding = new Padding(20, 10, 10, 10);
            customerEditor.RowCount = 6;
            customerEditor.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            customerEditor.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            customerEditor.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            customerEditor.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            customerEditor.RowStyles.Add(new RowStyle(SizeType.Absolute, 95F));
            customerEditor.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            customerEditor.Size = new Size(486, 715);
            customerEditor.TabIndex = 1;
            // 
            // customerFormTitle
            // 
            customerFormTitle.Dock = DockStyle.Fill;
            customerFormTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            customerFormTitle.ForeColor = Color.FromArgb(0, 43, 18);
            customerFormTitle.Location = new Point(24, 10);
            customerFormTitle.Margin = new Padding(4, 0, 4, 0);
            customerFormTitle.Name = "customerFormTitle";
            customerFormTitle.Size = new Size(448, 40);
            customerFormTitle.TabIndex = 0;
            customerFormTitle.Text = "Form Pelanggan";
            customerFormTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // customerNameField
            // 
            customerNameField.Controls.Add(_nama);
            customerNameField.Controls.Add(customerNameLabel);
            customerNameField.Dock = DockStyle.Fill;
            customerNameField.Location = new Point(24, 54);
            customerNameField.Margin = new Padding(4);
            customerNameField.Name = "customerNameField";
            customerNameField.Size = new Size(448, 64);
            customerNameField.TabIndex = 1;
            // 
            // _nama
            // 
            _nama.BorderStyle = BorderStyle.FixedSingle;
            _nama.Dock = DockStyle.Bottom;
            _nama.Font = new Font("Segoe UI", 9F);
            _nama.Location = new Point(0, 37);
            _nama.Margin = new Padding(4);
            _nama.Name = "_nama";
            _nama.Size = new Size(448, 27);
            _nama.TabIndex = 0;
            // 
            // customerNameLabel
            // 
            customerNameLabel.Dock = DockStyle.Top;
            customerNameLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            customerNameLabel.ForeColor = Color.FromArgb(90, 105, 94);
            customerNameLabel.Location = new Point(0, 0);
            customerNameLabel.Margin = new Padding(4, 0, 4, 0);
            customerNameLabel.Name = "customerNameLabel";
            customerNameLabel.Size = new Size(448, 25);
            customerNameLabel.TabIndex = 1;
            customerNameLabel.Text = "Nama pelanggan *";
            customerNameLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // customerPhoneField
            // 
            customerPhoneField.Controls.Add(_telepon);
            customerPhoneField.Controls.Add(customerPhoneLabel);
            customerPhoneField.Dock = DockStyle.Fill;
            customerPhoneField.Location = new Point(24, 126);
            customerPhoneField.Margin = new Padding(4);
            customerPhoneField.Name = "customerPhoneField";
            customerPhoneField.Size = new Size(448, 64);
            customerPhoneField.TabIndex = 2;
            // 
            // _telepon
            // 
            _telepon.BorderStyle = BorderStyle.FixedSingle;
            _telepon.Dock = DockStyle.Bottom;
            _telepon.Font = new Font("Segoe UI", 9F);
            _telepon.Location = new Point(0, 37);
            _telepon.Margin = new Padding(4);
            _telepon.Name = "_telepon";
            _telepon.Size = new Size(448, 27);
            _telepon.TabIndex = 0;
            // 
            // customerPhoneLabel
            // 
            customerPhoneLabel.Dock = DockStyle.Top;
            customerPhoneLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            customerPhoneLabel.ForeColor = Color.FromArgb(90, 105, 94);
            customerPhoneLabel.Location = new Point(0, 0);
            customerPhoneLabel.Margin = new Padding(4, 0, 4, 0);
            customerPhoneLabel.Name = "customerPhoneLabel";
            customerPhoneLabel.Size = new Size(448, 25);
            customerPhoneLabel.TabIndex = 1;
            customerPhoneLabel.Text = "Nomor telepon";
            customerPhoneLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // customerAddressField
            // 
            customerAddressField.Controls.Add(_alamat);
            customerAddressField.Controls.Add(customerAddressLabel);
            customerAddressField.Dock = DockStyle.Fill;
            customerAddressField.Location = new Point(24, 198);
            customerAddressField.Margin = new Padding(4);
            customerAddressField.Name = "customerAddressField";
            customerAddressField.Size = new Size(448, 64);
            customerAddressField.TabIndex = 3;
            // 
            // _alamat
            // 
            _alamat.BorderStyle = BorderStyle.FixedSingle;
            _alamat.Dock = DockStyle.Bottom;
            _alamat.Font = new Font("Segoe UI", 9F);
            _alamat.Location = new Point(0, 37);
            _alamat.Margin = new Padding(4);
            _alamat.Name = "_alamat";
            _alamat.Size = new Size(448, 27);
            _alamat.TabIndex = 0;
            // 
            // customerAddressLabel
            // 
            customerAddressLabel.Dock = DockStyle.Top;
            customerAddressLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            customerAddressLabel.ForeColor = Color.FromArgb(90, 105, 94);
            customerAddressLabel.Location = new Point(0, 0);
            customerAddressLabel.Margin = new Padding(4, 0, 4, 0);
            customerAddressLabel.Name = "customerAddressLabel";
            customerAddressLabel.Size = new Size(448, 25);
            customerAddressLabel.TabIndex = 1;
            customerAddressLabel.Text = "Alamat";
            customerAddressLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // customerButtons
            // 
            customerButtons.ColumnCount = 2;
            customerButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            customerButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            customerButtons.Controls.Add(customerAddButton, 0, 0);
            customerButtons.Controls.Add(customerEditButton, 1, 0);
            customerButtons.Controls.Add(customerDeleteButton, 0, 1);
            customerButtons.Controls.Add(customerResetButton, 1, 1);
            customerButtons.Dock = DockStyle.Fill;
            customerButtons.Location = new Point(20, 271);
            customerButtons.Margin = new Padding(0, 5, 0, 5);
            customerButtons.Name = "customerButtons";
            customerButtons.RowCount = 2;
            customerButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            customerButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            customerButtons.Size = new Size(456, 85);
            customerButtons.TabIndex = 4;
            // 
            // customerAddButton
            // 
            customerAddButton.BackColor = Color.FromArgb(0, 43, 18);
            customerAddButton.Dock = DockStyle.Fill;
            customerAddButton.FlatStyle = FlatStyle.Flat;
            customerAddButton.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            customerAddButton.ForeColor = Color.White;
            customerAddButton.Location = new Point(2, 2);
            customerAddButton.Margin = new Padding(2);
            customerAddButton.Name = "customerAddButton";
            customerAddButton.Size = new Size(224, 38);
            customerAddButton.TabIndex = 0;
            customerAddButton.Text = "Tambah";
            customerAddButton.UseVisualStyleBackColor = false;
            // 
            // customerEditButton
            // 
            customerEditButton.BackColor = Color.FromArgb(41, 107, 60);
            customerEditButton.Dock = DockStyle.Fill;
            customerEditButton.FlatStyle = FlatStyle.Flat;
            customerEditButton.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            customerEditButton.ForeColor = Color.White;
            customerEditButton.Location = new Point(230, 2);
            customerEditButton.Margin = new Padding(2);
            customerEditButton.Name = "customerEditButton";
            customerEditButton.Size = new Size(224, 38);
            customerEditButton.TabIndex = 1;
            customerEditButton.Text = "Simpan Perubahan";
            customerEditButton.UseVisualStyleBackColor = false;
            // 
            // customerDeleteButton
            // 
            customerDeleteButton.BackColor = Color.FromArgb(186, 26, 26);
            customerDeleteButton.Dock = DockStyle.Fill;
            customerDeleteButton.FlatStyle = FlatStyle.Flat;
            customerDeleteButton.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            customerDeleteButton.ForeColor = Color.White;
            customerDeleteButton.Location = new Point(2, 44);
            customerDeleteButton.Margin = new Padding(2);
            customerDeleteButton.Name = "customerDeleteButton";
            customerDeleteButton.Size = new Size(224, 39);
            customerDeleteButton.TabIndex = 2;
            customerDeleteButton.Text = "Hapus";
            customerDeleteButton.UseVisualStyleBackColor = false;
            // 
            // customerResetButton
            // 
            customerResetButton.BackColor = Color.FromArgb(235, 247, 236);
            customerResetButton.Dock = DockStyle.Fill;
            customerResetButton.FlatStyle = FlatStyle.Flat;
            customerResetButton.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            customerResetButton.ForeColor = Color.FromArgb(0, 43, 18);
            customerResetButton.Location = new Point(230, 44);
            customerResetButton.Margin = new Padding(2);
            customerResetButton.Name = "customerResetButton";
            customerResetButton.Size = new Size(224, 39);
            customerResetButton.TabIndex = 3;
            customerResetButton.Text = "Reset";
            customerResetButton.UseVisualStyleBackColor = false;
            // 
            // customerStatus
            // 
            customerStatus.AutoEllipsis = true;
            customerStatus.Dock = DockStyle.Fill;
            customerStatus.Font = new Font("Segoe UI", 8.5F);
            customerStatus.ForeColor = Color.FromArgb(41, 107, 60);
            customerStatus.Location = new Point(24, 361);
            customerStatus.Margin = new Padding(4, 0, 4, 0);
            customerStatus.Name = "customerStatus";
            customerStatus.Size = new Size(448, 344);
            customerStatus.TabIndex = 5;
            customerStatus.Text = "Siap";
            customerStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FormPelanggan
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(241, 252, 242);
            ClientSize = new Size(1580, 851);
            Controls.Add(customerContent);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(4);
            MinimumSize = new Size(1346, 801);
            Name = "FormPelanggan";
            Text = "Data Pelanggan - Arbay Farm";
            customerContent.ResumeLayout(false);
            customerLayout.ResumeLayout(false);
            customerHeading.ResumeLayout(false);
            customerWorkspace.ResumeLayout(false);
            customerCatalog.ResumeLayout(false);
            customerSearchPanel.ResumeLayout(false);
            customerSearchPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)customerGrid).EndInit();
            customerEditor.ResumeLayout(false);
            customerNameField.ResumeLayout(false);
            customerNameField.PerformLayout();
            customerPhoneField.ResumeLayout(false);
            customerPhoneField.PerformLayout();
            customerAddressField.ResumeLayout(false);
            customerAddressField.PerformLayout();
            customerButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel customerContent;
        private TableLayoutPanel customerLayout;
        private Panel customerHeading;
        private Label customerTitle;
        private Label customerSubtitle;
        private TableLayoutPanel customerWorkspace;
        private TableLayoutPanel customerCatalog;
        private TableLayoutPanel customerSearchPanel;
        private TextBox customerSearch;
        private Button customerRefreshButton;
        private DataGridView customerGrid;
        private TableLayoutPanel customerEditor;
        private Label customerFormTitle;
        private Panel customerNameField;
        private Label customerNameLabel;
        private TextBox _nama;
        private Panel customerPhoneField;
        private Label customerPhoneLabel;
        private TextBox _telepon;
        private Panel customerAddressField;
        private Label customerAddressLabel;
        private TextBox _alamat;
        private TableLayoutPanel customerButtons;
        private Button customerAddButton;
        private Button customerEditButton;
        private Button customerDeleteButton;
        private Button customerResetButton;
        private Label customerStatus;
    }
}