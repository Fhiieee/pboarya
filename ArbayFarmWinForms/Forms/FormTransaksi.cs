using ArbayFarmWinForms.Models;
using ArbayFarmWinForms.Services;

namespace ArbayFarmWinForms.Forms
{
    public partial class FormTransaksi : Form
    {
        private readonly Pengguna _pengguna;
        private Panel _pageContent = null!;
        private readonly ProdukService _produkService = new();
        private readonly PelangganService _pelangganService = new();
        private readonly TransaksiService _transaksiService = new();
        private readonly List<DetailTransaksi> _keranjang = new();
        private readonly ComboBox _produk = new();
        private readonly ComboBox _pelanggan = new();
        private readonly NumericUpDown _jumlah = new();
        private readonly DataGridView _grid = ArbayFarmShell.CreateGrid();
        private readonly Label _total = ArbayFarmShell.MakeLabel("Rp 0", 18F, FontStyle.Bold, ArbayFarmShell.Secondary);
        private readonly Label _status = ArbayFarmShell.MakeLabel("Pilih produk untuk memulai transaksi.", 8.5F, FontStyle.Regular, ArbayFarmShell.TextMuted);

        public FormTransaksi() : this(new Admin { Nama = "Admin", Username = "admin" }) { }

        public FormTransaksi(Pengguna pengguna)
        {
            _pengguna = pengguna;
            InitializeComponent();
            Load += (_, _) => MuatPilihan();
        }

        private void BuildView(Panel content)
        {
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            var heading = new Panel();
            var title = ArbayFarmShell.MakeLabel("Transaksi Penjualan", 19F, FontStyle.Bold, ArbayFarmShell.Primary);
            title.SetBounds(0, 0, 600, 32);
            var subtitle = ArbayFarmShell.MakeLabel("Pilih produk, atur jumlah, lalu simpan transaksi.", 9F, FontStyle.Regular, ArbayFarmShell.TextMuted);
            subtitle.SetBounds(2, 36, 600, 20);
            heading.Controls.Add(title); heading.Controls.Add(subtitle);
            var controls = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 2, BackColor = ArbayFarmShell.Surface, Padding = new Padding(12) };
            controls.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            controls.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
            controls.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12));
            controls.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18));
            controls.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            controls.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            AddControl(controls, "Pelanggan (opsional)", _pelanggan, 0, 0);
            AddControl(controls, "Produk", _produk, 1, 0);
            AddControl(controls, "Jumlah", _jumlah, 2, 0);
            var add = MakeButton("Tambah ke Keranjang", ArbayFarmShell.Secondary, Color.White);
            add.Dock = DockStyle.Bottom;
            add.Click += (_, _) => TambahKeKeranjang();
            controls.Controls.Add(add, 3, 0);
            _status.Dock = DockStyle.Fill;
            controls.Controls.Add(_status, 0, 1);
            controls.SetColumnSpan(_status, 4);

            var basket = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = ArbayFarmShell.Surface, Padding = new Padding(12), Margin = new Padding(0, 10, 0, 0) };
            basket.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            basket.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            basket.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            _grid.AutoGenerateColumns = false;
            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "NamaProduk", DataPropertyName = "NamaProduk", HeaderText = "PRODUK" });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Jumlah", DataPropertyName = "Jumlah", HeaderText = "JUMLAH" });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "HargaSatuan", DataPropertyName = "HargaSatuan", HeaderText = "HARGA SATUAN", DefaultCellStyle = new DataGridViewCellStyle { Format = "'Rp' #,##0" } });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Subtotal", DataPropertyName = "Subtotal", HeaderText = "SUBTOTAL", DefaultCellStyle = new DataGridViewCellStyle { Format = "'Rp' #,##0" } });
            _grid.Columns["Subtotal"].DefaultCellStyle.Format = "'Rp' #,##0";
            var basketTitle = ArbayFarmShell.MakeLabel("Keranjang Transaksi", 12F, FontStyle.Bold, ArbayFarmShell.Primary);
            basketTitle.Dock = DockStyle.Fill;
            basket.Controls.Add(basketTitle, 0, 0);
            basket.Controls.Add(_grid, 0, 1);
            var footer = new Panel { Dock = DockStyle.Fill };
            _total.Dock = DockStyle.Right;
            _total.TextAlign = ContentAlignment.MiddleRight;
            var save = MakeButton("Simpan Transaksi", ArbayFarmShell.Primary, Color.White);
            save.Dock = DockStyle.Left;
            save.Width = 180;
            save.Click += (_, _) => SimpanTransaksi();
            footer.Controls.Add(_total);
            footer.Controls.Add(save);
            basket.Controls.Add(footer, 0, 2);
            layout.Controls.Add(heading, 0, 0);
            layout.Controls.Add(controls, 0, 1);
            layout.Controls.Add(basket, 0, 2);
            content.Controls.Add(layout);
        }

        private static void AddControl(TableLayoutPanel parent, string caption, Control input, int column, int row)
        {
            var field = new Panel { Dock = DockStyle.Fill, Padding = new Padding(4, 0, 8, 0) };
            var label = ArbayFarmShell.MakeLabel(caption, 8F, FontStyle.Bold, ArbayFarmShell.TextMuted);
            label.Dock = DockStyle.Top;
            label.Height = 20;
            input.Dock = DockStyle.Bottom;
            if (input is ComboBox combo) { combo.DropDownStyle = ComboBoxStyle.DropDownList; combo.Font = new Font("Segoe UI", 9F); }
            if (input is NumericUpDown number) { number.Minimum = 1; number.Maximum = 100000; number.Value = 1; }
            field.Controls.Add(input); field.Controls.Add(label);
            parent.Controls.Add(field, column, row);
        }

        private static Button MakeButton(string text, Color back, Color fore) => new()
        {
            Text = text, Height = 36, Margin = new Padding(3), BackColor = back, ForeColor = fore,
            FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
        };

        private void MuatPilihan()
        {
            try
            {
                _produk.DataSource = _produkService.GetAll().Where(p => p.Stok > 0).ToList();
                _produk.DisplayMember = nameof(Produk.Nama);
                _produk.ValueMember = nameof(Produk.Id);
                _pelanggan.DataSource = _pelangganService.GetAll();
                _pelanggan.DisplayMember = nameof(Pelanggan.Nama);
                _pelanggan.ValueMember = nameof(Pelanggan.Id);
                _pelanggan.SelectedIndex = -1;
            }
            catch (Exception ex) { TampilkanError("Gagal memuat pilihan transaksi", ex); }
        }

        private void TambahKeKeranjang()
        {
            if (_produk.SelectedItem is not Produk produk) { MessageBox.Show("Pilih produk terlebih dahulu.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            var qty = decimal.ToInt32(_jumlah.Value);
            if (qty > produk.Stok) { MessageBox.Show("Jumlah melebihi stok tersedia.", "Stok tidak cukup", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            var detail = _keranjang.FirstOrDefault(x => x.ProdukId == produk.Id);
            if (detail != null)
            {
                if (detail.Jumlah + qty > produk.Stok) { MessageBox.Show("Jumlah keranjang melebihi stok tersedia.", "Stok tidak cukup", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                detail.Jumlah += qty;
            }
            else _keranjang.Add(new DetailTransaksi { ProdukId = produk.Id, NamaProduk = produk.Nama, HargaSatuan = produk.Harga, Jumlah = qty });
            PerbaruiKeranjang();
            _status.Text = $"{produk.Nama} ditambahkan ke keranjang.";
        }

        private void PerbaruiKeranjang()
        {
            _grid.DataSource = null;
            _grid.DataSource = _keranjang.Select(d => new { d.NamaProduk, d.Jumlah, d.HargaSatuan, Subtotal = d.Jumlah * d.HargaSatuan }).ToList();
            _grid.Columns["NamaProduk"].HeaderText = "PRODUK";
            _grid.Columns["Jumlah"].HeaderText = "JUMLAH";
            _grid.Columns["HargaSatuan"].HeaderText = "HARGA SATUAN";
            _grid.Columns["HargaSatuan"].DefaultCellStyle.Format = "'Rp' #,##0";
            _grid.Columns["Subtotal"].HeaderText = "SUBTOTAL";
            _grid.Columns["Subtotal"].DefaultCellStyle.Format = "'Rp' #,##0";
            _total.Text = $"TOTAL  Rp {_keranjang.Sum(d => d.Jumlah * d.HargaSatuan):N0}";
        }

        private void SimpanTransaksi()
        {
            if (_keranjang.Count == 0) { MessageBox.Show("Keranjang masih kosong.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            var transaksi = new Transaksi { PenggunaId = _pengguna.Id, PelangganId = _pelanggan.SelectedItem is Pelanggan p ? p.Id : null };
            try
            {
                _transaksiService.Simpan(transaksi, _keranjang);
                MessageBox.Show($"Transaksi #{transaksi.Id} berhasil disimpan. Total Rp {transaksi.Total:N0}.", "Transaksi berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _keranjang.Clear();
                PerbaruiKeranjang();
                MuatPilihan();
                _status.Text = "Transaksi berhasil disimpan dan stok diperbarui.";
            }
            catch (Exception ex) { TampilkanError("Gagal menyimpan transaksi", ex); }
        }

        private void TampilkanError(string title, Exception ex)
        {
            _status.Text = ex.Message;
            MessageBox.Show(ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
