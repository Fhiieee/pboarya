
using Microsoft.Data.Sqlite;
using ArbayFarmWinForms.Services;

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
                    stok INTEGER NOT NULL CHECK (stok >= 0),
                    satuan TEXT NOT NULL DEFAULT 'butir'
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
                    nama_produk TEXT NOT NULL DEFAULT '',
                    jumlah INTEGER NOT NULL CHECK (jumlah > 0),
                    harga_satuan NUMERIC NOT NULL CHECK (harga_satuan >= 0),
                    subtotal NUMERIC NOT NULL CHECK (subtotal >= 0),
                    satuan TEXT NOT NULL DEFAULT 'butir',
                    FOREIGN KEY (transaksi_id) REFERENCES transaksi(id) ON DELETE CASCADE,
                    FOREIGN KEY (produk_id) REFERENCES produk(id)
                );

                ";
            command.ExecuteNonQuery();

            using (var migration = connection.CreateCommand())
            {
                migration.CommandText = "PRAGMA table_info(produk)";
                using var reader = migration.ExecuteReader();
                var hasUnit = false;
                while (reader.Read())
                {
                    if (reader["name"].ToString() == "satuan") hasUnit = true;
                }

                if (!hasUnit)
                {
                    reader.Close();
                    migration.CommandText = "ALTER TABLE produk ADD COLUMN satuan TEXT NOT NULL DEFAULT 'butir'";
                    migration.ExecuteNonQuery();
                }
            }

            using (var migration = connection.CreateCommand())
            {
                migration.CommandText = "PRAGMA table_info(detail_transaksi)";
                using var reader = migration.ExecuteReader();
                var hasUnit = false;
                while (reader.Read())
                {
                    if (reader["name"].ToString() == "satuan") hasUnit = true;
                }

                if (!hasUnit)
                {
                    reader.Close();
                    migration.CommandText = "ALTER TABLE detail_transaksi ADD COLUMN satuan TEXT NOT NULL DEFAULT 'butir'";
                    migration.ExecuteNonQuery();
                }
            }

            using (var migration = connection.CreateCommand())
            {
                migration.CommandText = "PRAGMA table_info(detail_transaksi)";
                using var reader = migration.ExecuteReader();
                var hasProductName = false;
                while (reader.Read())
                {
                    if (reader["name"].ToString() == "nama_produk") hasProductName = true;
                }

                if (!hasProductName)
                {
                    reader.Close();
                    migration.CommandText = "ALTER TABLE detail_transaksi ADD COLUMN nama_produk TEXT NOT NULL DEFAULT ''";
                    migration.ExecuteNonQuery();
                }
            }

            using var seed = connection.CreateCommand();
            seed.CommandText = @"
                INSERT OR IGNORE INTO pengguna (username, password, nama, peran)
                VALUES (@adminUsername, @adminPassword, 'Administrator', 'Admin');
                INSERT OR IGNORE INTO pengguna (username, password, nama, peran)
                VALUES (@cashierUsername, @cashierPassword, 'Kasir Arbay Farm', 'Kasir');";
            seed.Parameters.AddWithValue("@adminUsername", "admin");
            seed.Parameters.AddWithValue("@adminPassword", PasswordHasher.Hash("admin123"));
            seed.Parameters.AddWithValue("@cashierUsername", "kasir");
            seed.Parameters.AddWithValue("@cashierPassword", PasswordHasher.Hash("kasir123"));
            seed.ExecuteNonQuery();
        }

        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection(ConnectionString);
        }
    }
}
