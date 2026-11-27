
using Microsoft.Data.Sqlite;

namespace ArbayFarmWinForms
{
    public static class DatabaseHelper
    {
        private static readonly string DatabasePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ArbayFarmWinForms",
            "arbay_farm.db");

        private static readonly string ConnectionString = new SqliteConnectionStringBuilder
        {
            DataSource = DatabasePath,
            ForeignKeys = true
        }.ToString();

        static DatabaseHelper()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(DatabasePath)!);

            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS pengguna (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    username TEXT NOT NULL UNIQUE,
                    password TEXT NOT NULL,
                    nama TEXT NOT NULL,
                    peran TEXT NOT NULL CHECK (peran IN ('Admin', 'Kasir'))
                );

                CREATE TABLE IF NOT EXISTS produk (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    nama TEXT NOT NULL,
                    harga NUMERIC NOT NULL CHECK (harga >= 0),
                    stok INTEGER NOT NULL CHECK (stok >= 0)
                );

                CREATE TABLE IF NOT EXISTS pelanggan (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    nama TEXT NOT NULL,
                    telepon TEXT,
                    alamat TEXT
                );

                CREATE TABLE IF NOT EXISTS transaksi (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    tanggal TEXT NOT NULL,
                    pelanggan_id INTEGER NULL,
                    pengguna_id INTEGER NOT NULL,
                    total NUMERIC NOT NULL CHECK (total >= 0),
                    FOREIGN KEY (pelanggan_id) REFERENCES pelanggan(id) ON DELETE SET NULL,
                    FOREIGN KEY (pengguna_id) REFERENCES pengguna(id)
                );

                CREATE TABLE IF NOT EXISTS detail_transaksi (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    transaksi_id INTEGER NOT NULL,
                    produk_id INTEGER NOT NULL,
                    jumlah INTEGER NOT NULL CHECK (jumlah > 0),
                    harga_satuan NUMERIC NOT NULL CHECK (harga_satuan >= 0),
                    subtotal NUMERIC NOT NULL CHECK (subtotal >= 0),
                    FOREIGN KEY (transaksi_id) REFERENCES transaksi(id) ON DELETE CASCADE,
                    FOREIGN KEY (produk_id) REFERENCES produk(id)
                );

                INSERT OR IGNORE INTO pengguna (username, password, nama, peran)
                VALUES ('admin', 'admin123', 'Administrator', 'Admin');";
            command.ExecuteNonQuery();
        }

        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection(ConnectionString);
        }
    }
}
