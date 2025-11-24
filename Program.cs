using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using System.Diagnostics;
using System.Linq.Expressions;

namespace _17_11_2025_bangkit_bayu_p_rekap_data_pasien
{
    internal class Program
    {

        static SQLiteConnection connection;
        static string databaseName = "database/pasien_rumah_sakit.db";
        public static void TampilkanMenu()
        {
            Console.WriteLine("Menu Rekap Data Pasien");
            Console.WriteLine("1. Tambah Data Pasien");
            Console.WriteLine("2. Tampilkan Data Pasien");
            Console.WriteLine("3. Edit Data Pasien");
            Console.WriteLine("4. Hapus Data Pasien");
            Console.WriteLine("5. Cari Data Pasien");
            Console.WriteLine("6. Keluar");
            Console.Write("Pilih menu diatas [1-6]: ");
        }

        public static void TambahDataPasien()
        {
            string Query = @"INSERT INTO Pasien(nama_pasien, umur_pasien, tanggal_lahir, no_telepon, alamat_pasien, penyakit_pasien) VALUES (@nama, @umur, @tanggal, @notlp, @alamat, @penyakit)";

            Console.WriteLine("================================");
            Console.WriteLine("      Tambah Data Pasien        ");
            Console.WriteLine("================================");

            Console.Write("Masukkan nama pasien: ");
            string namaPasien = Console.ReadLine();

            Console.Write("Masukkan umur pasien: ");
            int umurPasien = int.Parse(Console.ReadLine());

            Console.Write("Masukkan tanggal lahir pasien (YYYY-MM-DD): ");
            string tanggalLahir = Console.ReadLine();

            Console.Write("Masukkan no telepon pasien: ");
            string noTelepon = Console.ReadLine();

            Console.Write("Masukkan alamat pasien: ");
            string alamatPasien = Console.ReadLine();

            Console.Write("Masukkan penyakit pasien: ");
            string penyakitPasien = Console.ReadLine();

            if(string.IsNullOrEmpty(namaPasien) || string.IsNullOrEmpty(tanggalLahir) || string.IsNullOrEmpty(alamatPasien) || string.IsNullOrEmpty(penyakitPasien) || string.IsNullOrEmpty(noTelepon))
            {
                Console.WriteLine("Data tidak boleh kosong. Silakan coba lagi!");
                return;
            }

            if(umurPasien <= 0)
            {
                Console.WriteLine("umur pasien dan no telepon tidak boleh 0 dan harus bilangan positif. Silahkan coba lagi!");
                return;
            }

            try
            {
                using (SQLiteCommand cmd = new SQLiteCommand(Query, connection))
                {
                    cmd.Parameters.AddWithValue("@nama", namaPasien);
                    cmd.Parameters.AddWithValue("@umur", umurPasien);
                    cmd.Parameters.AddWithValue("@tanggal", tanggalLahir);
                    cmd.Parameters.AddWithValue("@notlp", noTelepon);
                    cmd.Parameters.AddWithValue("@alamat", alamatPasien);
                    cmd.Parameters.AddWithValue("@penyakit", penyakitPasien);
                    int result = cmd.ExecuteNonQuery();
                    if (result < 0)
                    {
                        Console.WriteLine("GAGAL: data pasien gagal ditambahkan.");
                    }
                    else
                    {
                        Console.WriteLine("SUKSES: data pasien berhasil ditambahkan.");
                    }
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return;
            }
        }

        public static void EditDataPasien()
        {

            Console.WriteLine("================================");
            Console.WriteLine("        Edit Data Pasien        ");
            Console.WriteLine("================================");
            Console.WriteLine("Edit Data Pasien Berdasarkan: ");
            Console.WriteLine("1. Nama Pasien");
            Console.WriteLine("2. ID Pasien");
            Console.Write("Pilih Opsi diatas dengan memasukkan angka [1-2]: ");

            int choice = int.Parse(Console.ReadLine());

            switch(choice) {
                case 1:
                    Console.Write("Masukkan nama pasien yang ingin anda edit: ");
                    string namaDicari = Console.ReadLine();
                    string Query = "SELECT COUNT(1) FROM Pasien WHERE nama_pasien = @nama";
                    try
                    {


                        using (SQLiteCommand cmd = new SQLiteCommand(Query, connection))
                        {
                            cmd.Parameters.AddWithValue("@nama", namaDicari);
                            object result = cmd.ExecuteScalar();

                            int count = Convert.ToInt32(result);
                            //convert digunakan untuk mengubah tipe data apapun termasuk object

                            if (count == 0)
                            {
                                Console.WriteLine("Maaf, data pasien yang ingin anda edit tidak ada");
                            }
                            else
                            {
                                string updateQuery = @"UPDATE Pasien SET nama_pasien = @nama , umur_pasien = @umur, tanggal_lahir = @tanggal, no_telepon = @notlp, alamat_pasien = @alamat, penyakit_pasien = @penyakit WHERE nama_pasien = @nama_dicari";
                                Console.Write("Masukkan nama pasien: ");
                                string namaPasien = Console.ReadLine();

                                Console.Write("Masukkan umur pasien: ");
                                int umurPasien = int.Parse(Console.ReadLine());

                                Console.Write("Masukkan tanggal lahir pasien (YYYY-MM-DD): ");
                                string tanggalLahir = Console.ReadLine();

                                Console.Write("Masukkan no telepon pasien: ");
                                string noTelepon = Console.ReadLine();

                                Console.Write("Masukkan alamat pasien: ");
                                string alamatPasien = Console.ReadLine();

                                Console.Write("Masukkan penyakit pasien: ");
                                string penyakitPasien = Console.ReadLine();

                                if (string.IsNullOrEmpty(namaPasien) || string.IsNullOrEmpty(tanggalLahir) || string.IsNullOrEmpty(alamatPasien) || string.IsNullOrEmpty(penyakitPasien) || string.IsNullOrEmpty(noTelepon))
                                {
                                    Console.WriteLine("Data tidak boleh kosong. Silakan coba lagi!");
                                    return;
                                }

                                if (umurPasien <= 0)
                                {
                                    Console.WriteLine("umur pasien dan no telepon tidak boleh 0 dan harus bilangan positif. Silahkan coba lagi!");
                                    return;
                                }

                                using (SQLiteCommand cmd2 = new SQLiteCommand(updateQuery, connection))
                                {
                                    cmd2.Parameters.AddWithValue("@nama_dicari", namaDicari);
                                    cmd2.Parameters.AddWithValue("@nama", namaPasien);
                                    cmd2.Parameters.AddWithValue("@umur", umurPasien);
                                    cmd2.Parameters.AddWithValue("@tanggal", tanggalLahir);
                                    cmd2.Parameters.AddWithValue("@notlp", noTelepon);
                                    cmd2.Parameters.AddWithValue("@alamat", alamatPasien);
                                    cmd2.Parameters.AddWithValue("@penyakit", penyakitPasien);
                                    int result2 = cmd2.ExecuteNonQuery();
                                    if (result2 < 0)
                                    {
                                        Console.WriteLine("GAGAL: data pasien gagal diedit.");
                                    }
                                    else
                                    {
                                        Console.WriteLine("SUKSES: data pasien berhasil diedit.");
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                        return;
                    }
                    break;
            case 2:
                    Console.Write("Masukkan id pasien yang ingin anda edit: ");
                    string idDicari = Console.ReadLine();
                    string Query2 = "SELECT COUNT(1) FROM Pasien WHERE id_pasien = @id";
                    try
                    {
                        using (SQLiteCommand cmd = new SQLiteCommand(Query2, connection))
                        {
                            cmd.Parameters.AddWithValue("@id", idDicari);
                            object result = cmd.ExecuteScalar();

                            int count = Convert.ToInt32(result);
                            //convert digunakan untuk mengubah tipe data apapun termasuk object

                            if (count == 0)
                            {
                                Console.WriteLine("Maaf, data pasien yang ingin anda edit tidak ada");
                            }
                            else
                            {
                                string updateQuery = @"UPDATE Pasien SET nama_pasien = @nama , umur_pasien = @umur, tanggal_lahir = @tanggal, no_telepon = @notlp, alamat_pasien = @alamat, penyakit_pasien = @penyakit WHERE id_pasien = @id_dicari";
                                Console.Write("Masukkan nama pasien: ");
                                string namaPasien = Console.ReadLine();

                                Console.Write("Masukkan umur pasien: ");
                                int umurPasien = int.Parse(Console.ReadLine());

                                Console.Write("Masukkan tanggal lahir pasien (YYYY-MM-DD): ");
                                string tanggalLahir = Console.ReadLine();

                                Console.Write("Masukkan no telepon pasien: ");
                                string noTelepon = Console.ReadLine();

                                Console.Write("Masukkan alamat pasien: ");
                                string alamatPasien = Console.ReadLine();

                                Console.Write("Masukkan penyakit pasien: ");
                                string penyakitPasien = Console.ReadLine();

                                if (string.IsNullOrEmpty(namaPasien) || string.IsNullOrEmpty(tanggalLahir) || string.IsNullOrEmpty(alamatPasien) || string.IsNullOrEmpty(penyakitPasien) || string.IsNullOrEmpty(noTelepon))
                                {
                                    Console.WriteLine("Data tidak boleh kosong. Silakan coba lagi!");
                                    return;
                                }

                                if (umurPasien <= 0)
                                {
                                    Console.WriteLine("umur pasien dan no telepon tidak boleh 0 dan harus bilangan positif. Silahkan coba lagi!");
                                    return;
                                }

                                using (SQLiteCommand cmd2 = new SQLiteCommand(updateQuery, connection))
                                {
                                    cmd2.Parameters.AddWithValue("@id_dicari", idDicari);
                                    cmd2.Parameters.AddWithValue("@nama", namaPasien);
                                    cmd2.Parameters.AddWithValue("@umur", umurPasien);
                                    cmd2.Parameters.AddWithValue("@tanggal", tanggalLahir);
                                    cmd2.Parameters.AddWithValue("@notlp", noTelepon);
                                    cmd2.Parameters.AddWithValue("@alamat", alamatPasien);
                                    cmd2.Parameters.AddWithValue("@penyakit", penyakitPasien);
                                    int result2 = cmd2.ExecuteNonQuery();
                                    if (result2 < 0)
                                    {
                                        Console.WriteLine("GAGAL: data pasien gagal diedit.");
                                    }
                                    else
                                    {
                                        Console.WriteLine("SUKSES: data pasien berhasil diedit.");
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                        return;
                    }
                    break;
            }
        }

        static void TampilkanDataPasien()
        {
            Console.WriteLine("================================");
            Console.WriteLine("       Rekap Data Pasien        ");
            Console.WriteLine("================================");

            string Query = "SELECT * FROM Pasien ORDER BY id_pasien ASC";
            using(SQLiteCommand cmd = new SQLiteCommand(Query, connection))
            {
                using(SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    if(!reader.HasRows)
                    {
                        Console.WriteLine("Data pasien kosong.");
                        return;
                    }

                    Console.WriteLine("==============================================================================================");
                    Console.WriteLine("ID | NAMA          | UMUR | TANGGAL LAHIR     | NO TELEPON       | ALAMAT        | PENYAKIT   ");
                    Console.WriteLine("==============================================================================================");
                    while(reader.Read())
                    {
                        int id = reader.GetInt32(0);
                        string nama = reader.GetString(1);
                        int umur = reader.GetInt32(2);
                        string tanggalLahir = reader.GetString(3);
                        string noTelepon = reader.GetString(4);
                        string alamat = reader.GetString(5);
                        string penyakit = reader.GetString(6);
                        Console.WriteLine($"{id}|{nama, -15}|{umur, -8}|{tanggalLahir,-20}|{noTelepon,-10}|{alamat, -10}|{penyakit,-8}");
                    }

                }
            }
        }

        static void Main(string[] args)
        {
            InitizializeDatabase();

            Console.WriteLine("================================");
            Console.WriteLine("       REKAP DATA PASIEN        ");
            Console.WriteLine("     BY BANGKIT BAYU PRASETYO   ");
            Console.WriteLine("================================");


            bool isRunning = true;
            while (isRunning)

            {
            TampilkanMenu();
            int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        TambahDataPasien();
                        break;
                    case 2:
                        TampilkanDataPasien();
                        break;
                    case 3:
                        EditDataPasien();
                        break;
                    case 6:
                        isRunning = false;
                        connection.Close();
                        Console.WriteLine("Terima kasih telah menggunakan aplikasi ini.");
                        Console.Clear();
                        break;
                    default:
                        Console.WriteLine("Menu tidak tersedia.");
                        break;
                }
            }
        }

        static void InitizializeDatabase()
        {
            try
            {
                connection = new SQLiteConnection($"Data Source={databaseName};Version=3");
                if (!System.IO.File.Exists(databaseName))
                {
                    SQLiteConnection.CreateFile(databaseName);
                    Console.WriteLine("Database berhasil dibuat");
                }
                connection.Open();
                string createTableQuery = @"
CREATE TABLE IF NOT EXISTS Pasien (
id_pasien INTEGER PRIMARY KEY AUTOINCREMENT,
nama_pasien TEXT NOT NULL,
umur_pasien INTEGER NOT NULL,
tanggal_lahir TEXT NOT NULL,
no_telepon TEXT NOT NULL,
alamat_pasien TEXT NOT NULL,
penyakit_pasien TEXT NOT NULL
)";
                using (SQLiteCommand command = new SQLiteCommand(createTableQuery, connection))
                {
                    command.ExecuteNonQuery();
                }
                Console.WriteLine("Database Pasien Siap Dibuat");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inisialisasi database: {ex.Message}");
            }
        }
    }
}
