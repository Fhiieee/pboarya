using System.ComponentModel;
using ArbayFarmWinForms.Models;
using ArbayFarmWinForms.Services;

namespace ArbayFarmWinForms.Forms
{
    public partial class FormPelanggan : Form
    {
        private readonly Pengguna _pengguna;
        private Panel _pageContent = null!;
        private readonly PelangganService _service = new();
        private List<Pelanggan> _allCustomers = new();
        private DataGridView _grid = null!;
        private Label _status = null!;
        private int _selectedId;

        public FormPelanggan() : this(new Admin { Nama = "Admin", Username = "admin" }) { }

        public FormPelanggan(Pengguna pengguna)
        {
            _pengguna = pengguna;
            InitializeComponent();
            _grid = customerGrid;
            _status = customerStatus;
            ApplyCustomerTheme();
            _pageContent = ArbayFarmShell.Build(this, _pengguna, "Pelanggan", customerContent);
            customerGrid.SelectionChanged += (_, _) => PilihBaris();
            customerSearch.TextChanged += (_, _) => TerapkanFilterPelanggan();
            customerRefreshButton.Click += (_, _) => MuatPelanggan();
            customerAddButton.Click += (_, _) => Simpan(false);
            customerEditButton.Click += (_, _) => Simpan(true);
            customerDeleteButton.Click += (_, _) => Hapus();
            customerResetButton.Click += (_, _) => Reset();
            Load += (_, _) =>
            {
                ArbayFarmShell.ConfigureHostedPage(this);
                if (!IsDesignTime) MuatPelanggan();
            };
        }

        private bool IsDesignTime => DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;

        private void ApplyCustomerTheme()
        {
            customerContent.BackColor = ArbayFarmShell.Background;
            customerLayout.BackColor = ArbayFarmShell.Background;
            customerWorkspace.BackColor = ArbayFarmShell.Surface;
            customerTitle.ForeColor = ArbayFarmShell.Primary;
            customerSubtitle.ForeColor = ArbayFarmShell.TextMuted;
            customerFormTitle.ForeColor = ArbayFarmShell.Primary;
            customerNameLabel.ForeColor = ArbayFarmShell.TextMuted;
            customerPhoneLabel.ForeColor = ArbayFarmShell.TextMuted;
            customerAddressLabel.ForeColor = ArbayFarmShell.TextMuted;
            customerStatus.ForeColor = ArbayFarmShell.Secondary;
            customerRefreshButton.BackColor = ArbayFarmShell.SoftGreen;
            customerAddButton.BackColor = ArbayFarmShell.Primary;
            customerEditButton.BackColor = ArbayFarmShell.Secondary;
            customerResetButton.BackColor = ArbayFarmShell.SoftGreen;
            customerGrid.BackgroundColor = ArbayFarmShell.Surface;
            customerGrid.EnableHeadersVisualStyles = false;
            customerGrid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = ArbayFarmShell.Primary,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold)
            };
            customerGrid.DefaultCellStyle = new DataGridViewCellStyle
            {
                Font = new Font("Segoe UI", 9F),
                SelectionBackColor = Color.FromArgb(188, 239, 196),
                SelectionForeColor = ArbayFarmShell.Primary
            };
            customerGrid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = ArbayFarmShell.SoftGreen };
        }

        private void MuatPelanggan()
        {
            try
            {
                _allCustomers = _service.GetAll();
                TerapkanFilterPelanggan();
                _grid.ClearSelection();
                _selectedId = 0;
                _status.Text = $"{_allCustomers.Count} pelanggan dimuat dari database lokal.";
            }
            catch (Exception ex) { TampilkanError("Gagal memuat pelanggan", ex); }
        }

        private void TerapkanFilterPelanggan()
        {
            var term = customerSearch.Text.Trim();
            var filtered = _allCustomers.Where(customer =>
                customer.Nama.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                customer.Telepon.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                customer.Alamat.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                customer.Id.ToString().Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
            _grid.DataSource = filtered;
            _grid.ClearSelection();
            _selectedId = 0;
            _status.Text = $"Menampilkan {filtered.Count} dari {_allCustomers.Count} pelanggan.";
        }

        private void PilihBaris()
        {
            if (_grid.CurrentRow?.DataBoundItem is not Pelanggan pelanggan) return;
            _selectedId = pelanggan.Id;
            _nama.Text = pelanggan.Nama;
            _telepon.Text = pelanggan.Telepon;
            _alamat.Text = pelanggan.Alamat;
        }

        private void Simpan(bool ubah)
        {
            if (ubah && _selectedId == 0)
            {
                MessageBox.Show("Pilih pelanggan yang akan diubah.", "Pelanggan belum dipilih", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(_nama.Text))
            {
                MessageBox.Show("Nama pelanggan wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _nama.Focus();
                return;
            }
            var pelanggan = new Pelanggan { Id = _selectedId, Nama = _nama.Text.Trim(), Telepon = _telepon.Text.Trim(), Alamat = _alamat.Text.Trim() };
            try
            {
                if (ubah) _service.Ubah(pelanggan); else _service.Tambah(pelanggan);
                MuatPelanggan();
                Reset();
                _status.Text = ubah ? "Data pelanggan berhasil diperbarui." : "Pelanggan baru berhasil ditambahkan.";
            }
            catch (Exception ex) { TampilkanError("Gagal menyimpan pelanggan", ex); }
        }

        private void Hapus()
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Pilih pelanggan yang akan dihapus.", "Pelanggan belum dipilih", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Hapus data pelanggan ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try { _service.Hapus(_selectedId); MuatPelanggan(); Reset(); }
            catch (Exception ex) { TampilkanError("Gagal menghapus pelanggan", ex); }
        }

        private void Reset()
        {
            _selectedId = 0;
            _nama.Clear();
            _telepon.Clear();
            _alamat.Clear();
            _grid.ClearSelection();
        }

        private void TampilkanError(string title, Exception ex)
        {
            _status.Text = ex.Message;
            MessageBox.Show(ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
