using System.Data;
using ArbayFarmWinForms.Models;
using ArbayFarmWinForms.Services;

namespace ArbayFarmWinForms.Forms
{
    public partial class FormLaporan : Form
    {
        private readonly Pengguna _pengguna;
        private Panel _pageContent = null!;
        private readonly LaporanService _service = new();
        private readonly DataGridView _grid = ArbayFarmShell.CreateGrid();
        private readonly DateTimePicker _tanggal = new();
        private readonly ComboBox _periode = new();
        private readonly Label _total = ArbayFarmShell.MakeLabel("Total penjualan: Rp 0", 13F, FontStyle.Bold, ArbayFarmShell.Secondary);

        public FormLaporan() : this(new Admin { Nama = "Admin", Username = "admin" }) { }

        public FormLaporan(Pengguna pengguna)
        {
            _pengguna = pengguna;
            InitializeComponent();
            Load += (_, _) => MuatLaporan();
        }

        private void BuildView(Panel content)
        {
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            var heading = new Panel();
            var title = ArbayFarmShell.MakeLabel("Laporan Penjualan", 19F, FontStyle.Bold, ArbayFarmShell.Primary);
            title.SetBounds(0, 0, 600, 32);
            var subtitle = ArbayFarmShell.MakeLabel("Tinjau transaksi berdasarkan periode harian atau bulanan.", 9F, FontStyle.Regular, ArbayFarmShell.TextMuted);
            subtitle.SetBounds(2, 36, 700, 20);
            heading.Controls.Add(title); heading.Controls.Add(subtitle);

            var filters = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = ArbayFarmShell.Surface, Padding = new Padding(12, 8, 12, 8), ColumnCount = 5, RowCount = 1 };
            filters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 64));
            filters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            filters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190));
            filters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            filters.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            _periode.DropDownStyle = ComboBoxStyle.DropDownList;
            _periode.Dock = DockStyle.Fill;
            _periode.Items.AddRange(new object[] { "Harian", "Bulanan" });
            _periode.SelectedIndex = 0;
            _tanggal.Dock = DockStyle.Fill;
            _tanggal.Format = DateTimePickerFormat.Short;
            _periode.SelectedIndexChanged += (_, _) => MuatLaporan();
            var show = new Button { Text = "Tampilkan Laporan", Dock = DockStyle.Fill, Margin = new Padding(4), BackColor = ArbayFarmShell.Primary, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8F, FontStyle.Bold) };
            show.Click += (_, _) => MuatLaporan();
            var periodLabel = ArbayFarmShell.MakeLabel("Periode:", 8.5F, FontStyle.Bold, ArbayFarmShell.TextMuted);
            periodLabel.Dock = DockStyle.Fill;
            periodLabel.TextAlign = ContentAlignment.MiddleLeft;
            _total.AutoSize = false;
            _total.Dock = DockStyle.Fill;
            _total.AutoEllipsis = true;
            _total.TextAlign = ContentAlignment.MiddleRight;
            filters.Controls.Add(periodLabel, 0, 0);
            filters.Controls.Add(_periode, 1, 0);
            filters.Controls.Add(_tanggal, 2, 0);
            filters.Controls.Add(show, 3, 0);
            filters.Controls.Add(_total, 4, 0);

            var report = new Panel { Dock = DockStyle.Fill, BackColor = ArbayFarmShell.Surface, Padding = new Padding(10) };
            _grid.AutoGenerateColumns = false;
            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "nomor_transaksi", DataPropertyName = "nomor_transaksi", HeaderText = "NO. TRANSAKSI" });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "tanggal", DataPropertyName = "tanggal", HeaderText = "TANGGAL" });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "pelanggan", DataPropertyName = "pelanggan", HeaderText = "PELANGGAN" });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "kasir", DataPropertyName = "kasir", HeaderText = "KASIR" });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "total", DataPropertyName = "total", HeaderText = "TOTAL", DefaultCellStyle = new DataGridViewCellStyle { Format = "'Rp' #,##0" } });
            report.Controls.Add(_grid);
            layout.Controls.Add(heading, 0, 0);
            layout.Controls.Add(filters, 0, 1);
            layout.Controls.Add(report, 0, 2);
            content.Controls.Add(layout);
        }

        private void MuatLaporan()
        {
            try
            {
                var data = _periode.SelectedIndex == 1
                    ? _service.GetLaporanBulanan(_tanggal.Value.Year, _tanggal.Value.Month)
                    : _service.GetLaporanHarian(_tanggal.Value.Date);
                _grid.DataSource = data;
                if (_grid.Columns.Contains("nomor_transaksi")) _grid.Columns["nomor_transaksi"].HeaderText = "NO. TRANSAKSI";
                if (_grid.Columns.Contains("tanggal")) _grid.Columns["tanggal"].HeaderText = "TANGGAL";
                if (_grid.Columns.Contains("pelanggan")) _grid.Columns["pelanggan"].HeaderText = "PELANGGAN";
                if (_grid.Columns.Contains("kasir")) _grid.Columns["kasir"].HeaderText = "KASIR";
                if (_grid.Columns.Contains("total")) { _grid.Columns["total"].HeaderText = "TOTAL"; _grid.Columns["total"].DefaultCellStyle.Format = "'Rp' #,##0"; }
                var totalPenjualan = data.Rows.Cast<DataRow>().Sum(row => row["total"] == DBNull.Value ? 0m : Convert.ToDecimal(row["total"]));
                _total.Text = $"{data.Rows.Count} transaksi    ·    Total penjualan: Rp {totalPenjualan:N0}";
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Gagal memuat laporan", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
