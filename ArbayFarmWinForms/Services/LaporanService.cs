
using System.Data;
using Microsoft.Data.Sqlite;

namespace ArbayFarmWinForms.Services
{
    public class LaporanService
    {
        // Mengambil laporan berdasarkan tanggal
        public DataTable GetLaporanHarian(DateTime tanggal)
        {
            DataTable data = new DataTable();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = @"
                    SELECT
                        t.id AS nomor_transaksi,
                        t.tanggal,
                        p.nama AS pelanggan,
                        u.nama AS kasir,
                        t.total
                    FROM transaksi t
                    LEFT JOIN pelanggan p ON t.pelanggan_id = p.id
                    JOIN pengguna u ON t.pengguna_id = u.id
                    WHERE t.tanggal >= @tanggal
                    AND t.tanggal < @tanggal_berikutnya
                    ORDER BY t.tanggal DESC";

                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@tanggal", tanggal.Date);
                    cmd.Parameters.AddWithValue(
                        "@tanggal_berikutnya", tanggal.Date.AddDays(1));

                    using (var reader = cmd.ExecuteReader())
                    {
                        data.Load(reader);
                    }
                }
            }

            return data;
        }

        public DataTable GetLaporanRentang(DateTime tanggalAwal, DateTime tanggalAkhir)
        {
            if (tanggalAkhir.Date < tanggalAwal.Date)
            {
                throw new ArgumentException("Tanggal akhir tidak boleh lebih awal dari tanggal awal.");
            }

            DataTable data = new DataTable();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqliteCommand(@"
                SELECT t.id AS nomor_transaksi, t.tanggal, p.nama AS pelanggan,
                       u.nama AS kasir, t.total
                FROM transaksi t
                LEFT JOIN pelanggan p ON t.pelanggan_id = p.id
                JOIN pengguna u ON t.pengguna_id = u.id
                WHERE t.tanggal >= @awal AND t.tanggal < @akhir
                ORDER BY t.tanggal DESC", conn);
            cmd.Parameters.AddWithValue("@awal", tanggalAwal.Date);
            cmd.Parameters.AddWithValue("@akhir", tanggalAkhir.Date.AddDays(1));
            using var reader = cmd.ExecuteReader();
            data.Load(reader);
            return data;
        }

        public DataTable GetDetailTransaksi(int transaksiId)
        {
            DataTable data = new DataTable();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqliteCommand(@"
                SELECT COALESCE(NULLIF(d.nama_produk, ''), p.nama) AS produk,
                       d.jumlah, d.satuan, d.harga_satuan, d.subtotal
                FROM detail_transaksi d
                LEFT JOIN produk p ON d.produk_id = p.id
                WHERE d.transaksi_id = @transaksiId
                ORDER BY d.id", conn);
            cmd.Parameters.AddWithValue("@transaksiId", transaksiId);
            using var reader = cmd.ExecuteReader();
            data.Load(reader);
            return data;
        }

        // Mengambil laporan berdasarkan bulan
        public DataTable GetLaporanBulanan(int tahun, int bulan)
        {
            DataTable data = new DataTable();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                DateTime awalBulan = new DateTime(tahun, bulan, 1);
                DateTime awalBulanBerikutnya = awalBulan.AddMonths(1);

                string query = @"
                    SELECT
                        t.id AS nomor_transaksi,
                        t.tanggal,
                        p.nama AS pelanggan,
                        u.nama AS kasir,
                        t.total
                    FROM transaksi t
                    LEFT JOIN pelanggan p ON t.pelanggan_id = p.id
                    JOIN pengguna u ON t.pengguna_id = u.id
                    WHERE t.tanggal >= @awal_bulan
                    AND t.tanggal < @awal_bulan_berikutnya
                    ORDER BY t.tanggal DESC";

                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@awal_bulan", awalBulan);
                    cmd.Parameters.AddWithValue(
                        "@awal_bulan_berikutnya", awalBulanBerikutnya);

                    using (var reader = cmd.ExecuteReader())
                    {
                        data.Load(reader);
                    }
                }
            }

            return data;
        }
    }
}
