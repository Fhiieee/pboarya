using ArbayFarmWinForms.Models;
using Microsoft.Data.Sqlite;

namespace ArbayFarmWinForms.Forms
{
    public partial class FormDashboard : Form
    {
        private readonly Pengguna _pengguna;
        private Panel _pageContent = null!;
        private Label _omzet = null!;
        private Label _transaksi = null!;
        private Label _stok = null!;
        private DataGridView _gridStok = null!;

        public FormDashboard() : this(new Admin { Nama = "Admin", Username = "Admin" })
        {
        }

        public FormDashboard(Pengguna pengguna)
        {
            _pengguna = pengguna;
            InitializeComponent();
            Text = "Dashboard - Arbay Farm POS";
            Load += (_, _) => LoadRingkasan();
            Activated += (_, _) => LoadRingkasan();
        }

        private void BuildDashboard(Panel content)
        {
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4 };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 104F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var heading = new Panel { Dock = DockStyle.Fill };
            var title = ArbayFarmShell.MakeLabel("Ringkasan Operasional", 19F, FontStyle.Bold, ArbayFarmShell.Primary);
            title.SetBounds(0, 0, 760, 32);
            var subtitle = ArbayFarmShell.MakeLabel("Pantau penjualan dan persediaan Arbay Farm hari ini.", 9F, FontStyle.Regular, ArbayFarmShell.TextMuted);
            subtitle.SetBounds(2, 36, 900, 22);
            heading.Controls.Add(title);
            heading.Controls.Add(subtitle);

            var cards = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, Margin = new Padding(0, 0, 0, 10) };
            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            _omzet = AddMetric(cards, 0, "OMZET HARI INI", "Rp 0");
            _transaksi = AddMetric(cards, 1, "TOTAL TRANSAKSI", "0 transaksi");
            _stok = AddMetric(cards, 2, "TOTAL STOK", "0 butir");

            var gridHeading = ArbayFarmShell.MakeLabel("Pantauan Stok Produk", 13F, FontStyle.Bold, ArbayFarmShell.Primary);
            gridHeading.Dock = DockStyle.Fill;
            gridHeading.TextAlign = ContentAlignment.MiddleLeft;
            _gridStok = ArbayFarmShell.CreateGrid();
            _gridStok.AutoGenerateColumns = false;
            _gridStok.Columns.Add(new DataGridViewTextBoxColumn { Name = "Nama", DataPropertyName = "nama", HeaderText = "NAMA PRODUK" });
            _gridStok.Columns.Add(new DataGridViewTextBoxColumn { Name = "Harga", DataPropertyName = "harga", HeaderText = "HARGA", DefaultCellStyle = new DataGridViewCellStyle { Format = "'Rp' #,##0" } });
            _gridStok.Columns.Add(new DataGridViewTextBoxColumn { Name = "Stok", DataPropertyName = "stok", HeaderText = "STOK" });
            _gridStok.Columns.Add(new DataGridViewTextBoxColumn { Name = "Status", DataPropertyName = "status", HeaderText = "STATUS" });

            layout.Controls.Add(heading, 0, 0);
            layout.Controls.Add(cards, 0, 1);
            layout.Controls.Add(gridHeading, 0, 2);
            layout.Controls.Add(_gridStok, 0, 3);
            content.Controls.Add(layout);
        }

        private static Label AddMetric(TableLayoutPanel parent, int column, string title, string initial)
        {
            var card = new Panel { Dock = DockStyle.Fill, BackColor = ArbayFarmShell.Surface, Margin = new Padding(0, 0, 10, 0), Padding = new Padding(16, 12, 12, 10) };
            var caption = ArbayFarmShell.MakeLabel(title, 8F, FontStyle.Bold, ArbayFarmShell.TextMuted);
            caption.Dock = DockStyle.Top;
            caption.Height = 20;
            var value = ArbayFarmShell.MakeLabel(initial, 18F, FontStyle.Bold, ArbayFarmShell.Secondary);
            value.Dock = DockStyle.Fill;
            card.Controls.Add(value);
            card.Controls.Add(caption);
            parent.Controls.Add(card, column, 0);
            return value;
        }

        private void LoadRingkasan()
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var omzetCommand = new SqliteCommand("SELECT COALESCE(SUM(total), 0) FROM transaksi WHERE date(tanggal) = date('now','localtime')", conn);
                _omzet.Text = $"Rp {Convert.ToDecimal(omzetCommand.ExecuteScalar()):N0}";
                using var transaksiCommand = new SqliteCommand("SELECT COUNT(*) FROM transaksi WHERE date(tanggal) = date('now','localtime')", conn);
                _transaksi.Text = $"{Convert.ToInt32(transaksiCommand.ExecuteScalar())} transaksi";
                using var stokCommand = new SqliteCommand("SELECT COALESCE(SUM(stok), 0) FROM produk", conn);
                _stok.Text = $"{Convert.ToInt32(stokCommand.ExecuteScalar()):N0} butir";
                using var gridCommand = new SqliteCommand("SELECT nama, harga, stok, CASE WHEN stok < 50 THEN 'Stok Rendah' ELSE 'Tersedia' END AS status FROM produk ORDER BY stok, nama", conn);
                using var reader = gridCommand.ExecuteReader();
                var table = new System.Data.DataTable();
                table.Load(reader);
                _gridStok.DataSource = table;
                _gridStok.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Gagal memuat dashboard", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label3_Click(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
        private void label9_Click(object sender, EventArgs e) { }
    }
}
