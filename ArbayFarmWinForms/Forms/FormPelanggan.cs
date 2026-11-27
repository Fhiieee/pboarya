using ArbayFarmWinForms.Models;
using ArbayFarmWinForms.Services;

namespace ArbayFarmWinForms.Forms
{
    public partial class FormPelanggan : Form
    {
        private readonly Pengguna _pengguna;
        private Panel _pageContent = null!;
        private readonly PelangganService _service = new();
        private readonly DataGridView _grid = ArbayFarmShell.CreateGrid();
        private readonly TextBox _nama = new();
        private readonly TextBox _telepon = new();
        private readonly TextBox _alamat = new();
        private readonly Label _status = ArbayFarmShell.MakeLabel("Siap", 8.5F, FontStyle.Regular, ArbayFarmShell.Secondary);
        private int _selectedId;

        public FormPelanggan() : this(new Admin { Nama = "Admin", Username = "admin" }) { }

        public FormPelanggan(Pengguna pengguna)
        {
            _pengguna = pengguna;
            InitializeComponent();
            Load += (_, _) => MuatPelanggan();
        }

        private void BuildView(Panel content)
        {
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            var heading = new Panel();
            var title = ArbayFarmShell.MakeLabel("Data Pelanggan", 19F, FontStyle.Bold, ArbayFarmShell.Primary);
            title.SetBounds(0, 0, 600, 32);
            var subtitle = ArbayFarmShell.MakeLabel("Kelola informasi pelanggan Arbay Farm.", 9F, FontStyle.Regular, ArbayFarmShell.TextMuted);
            subtitle.SetBounds(2, 36, 600, 20);
            heading.Controls.Add(title);
            heading.Controls.Add(subtitle);
            var workspace = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = ArbayFarmShell.Surface, Padding = new Padding(12) };
            workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68));
            workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
            _grid.Columns.Add("Id", "ID");
            _grid.Columns.Add("Nama", "NAMA PELANGGAN");
            _grid.Columns.Add("Telepon", "TELEPON");
            _grid.Columns.Add("Alamat", "ALAMAT");
            _grid.SelectionChanged += (_, _) => PilihBaris();
            var editor = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 6, Padding = new Padding(16, 8, 8, 8) };
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
            editor.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            editor.Controls.Add(ArbayFarmShell.MakeLabel("Form Pelanggan", 13F, FontStyle.Bold, ArbayFarmShell.Primary), 0, 0);
            AddField(editor, "Nama pelanggan *", _nama, 1);
            AddField(editor, "Nomor telepon", _telepon, 2);
            AddField(editor, "Alamat", _alamat, 3);
            var buttons = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, Margin = new Padding(0, 4, 0, 4) };
            buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            buttons.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            buttons.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            var add = MakeButton("Tambah", ArbayFarmShell.Primary, Color.White);
            var edit = MakeButton("Simpan Perubahan", ArbayFarmShell.Secondary, Color.White);
            var delete = MakeButton("Hapus", Color.FromArgb(186, 26, 26), Color.White);
            var reset = MakeButton("Reset", ArbayFarmShell.SoftGreen, ArbayFarmShell.Primary);
            add.Dock = edit.Dock = delete.Dock = reset.Dock = DockStyle.Fill;
            add.Click += (_, _) => Simpan(false);
            edit.Click += (_, _) => Simpan(true);
            delete.Click += (_, _) => Hapus();
            reset.Click += (_, _) => Reset();
            buttons.Controls.Add(add, 0, 0);
            buttons.Controls.Add(edit, 1, 0);
            buttons.Controls.Add(delete, 0, 1);
            buttons.Controls.Add(reset, 1, 1);
            editor.Controls.Add(buttons, 0, 4);
            _status.Dock = DockStyle.Fill;
            editor.Controls.Add(_status, 0, 5);
            workspace.Controls.Add(_grid, 0, 0);
            workspace.Controls.Add(editor, 1, 0);
            layout.Controls.Add(heading, 0, 0);
            layout.Controls.Add(workspace, 0, 1);
            content.Controls.Add(layout);
        }

        private static void AddField(TableLayoutPanel panel, string caption, TextBox input, int row)
        {
            var field = new Panel { Dock = DockStyle.Fill };
            var label = ArbayFarmShell.MakeLabel(caption, 8.5F, FontStyle.Bold, ArbayFarmShell.TextMuted);
            label.Dock = DockStyle.Top;
            label.Height = 20;
            input.Dock = DockStyle.Bottom;
            input.BorderStyle = BorderStyle.FixedSingle;
            input.Font = new Font("Segoe UI", 9F);
            field.Controls.Add(input);
            field.Controls.Add(label);
            panel.Controls.Add(field, 0, row);
        }

        private static Button MakeButton(string text, Color back, Color fore) => new()
        {
            Text = text,
            Width = 128,
            Height = 34,
            Margin = new Padding(2),
            BackColor = back,
            ForeColor = fore,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 8F, FontStyle.Bold)
        };

        private void MuatPelanggan()
        {
            try
            {
                _grid.DataSource = _service.GetAll();
                _grid.ClearSelection();
                _selectedId = 0;
                _status.Text = $"{_grid.Rows.Count} pelanggan dimuat dari database lokal.";
            }
            catch (Exception ex) { TampilkanError("Gagal memuat pelanggan", ex); }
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
