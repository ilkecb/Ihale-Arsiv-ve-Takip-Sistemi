using System.Data.SQLite;

namespace WinFormsApp1
{
    public partial class GirisEkrani : Form
    {
        public GirisEkrani() {
            InitializeComponent();
            VeritabaniKur();
        }

        private void VeritabaniKur()
        {
            string dbDosyasi = "ArsivIhaleDB.sqlite";

            if (!System.IO.File.Exists(dbDosyasi))
            {
                SQLiteConnection.CreateFile(dbDosyasi);

                string baglantiAdresi = @"Data Source=ArsivIhaleDB.sqlite;Version=3;";
                using(SQLiteConnection baglanti = new SQLiteConnection(baglantiAdresi))
                {
                    baglanti.Open();

                    string kurulumSorgusu = @"
                        CREATE TABLE Kullanicilar (
                            KullaniciID INTEGER PRIMARY KEY AUTOINCREMENT,
                            KullaniciAdi TEXT,
                            Sifre TEXT,
                            Ad TEXT,
                            Soyad TEXT,
                            TC TEXT,
                            Email TEXT,
                            Tel TEXT,
                            Unvan TEXT,
                            YetkiTuru TEXT
                        );

                        CREATE TABLE Ihaleler (
                            IhaleID INTEGER PRIMARY KEY AUTOINCREMENT,
                            IhaleNo TEXT,
                            IhaleAdi TEXT,
                            IsinBitisTarihi TEXT
                        );

                        CREATE TABLE Ihale_Komisyon (
                            ID INTEGER PRIMARY KEY AUTOINCREMENT,
                            IhaleID INTEGER,
                            KullaniciID INTEGER,
                            GorevTuru TEXT
                        );

                        CREATE TABLE Dokumanlar (
                            DokumanID INTEGER PRIMARY KEY AUTOINCREMENT,
                            IhaleID INTEGER,
                            DokumanAdi TEXT,
                            DosyaYolu TEXT
                        );
                        
                        -- Test için iki kullanici
                        INSERT INTO Kullanicilar (KullaniciAdi, Sifre, YetkiTuru, Email) VALUES ('admin', '1234', 'Admin', 'test-admin@emaili.com');
                        INSERT INTO Kullanicilar (KullaniciAdi, Sifre, YetkiTuru, Email) VALUES ('normal_user', '1234', 'Normal', 'test-normal@emaili.com');
                        -- Bitiþ tarihine tam 90 gün kalan test ihalesi (Bugün: 17 Aðustos 2026 -> 90 gün sonrasý: 15 Kasým 2026)
                        INSERT INTO Ihaleler (IhaleNo, IhaleAdi, IsinBitisTarihi) VALUES ('2026/TEST', 'Otomatik E-Posta Test Ýhalesi', '2026-11-15');
                        -- Bu test ihalesine komisyon atamalarý
                        INSERT INTO Ihale_Komisyon (IhaleID, KullaniciID, GorevTuru) VALUES (1, 1, 'Muayene');
                        INSERT INTO Ihale_Komisyon (IhaleID, KullaniciID, GorevTuru) VALUES (1, 2, 'Kontrol');
                    ";
                    
                    using(SQLiteCommand cmd = new SQLiteCommand(kurulumSorgusu, baglanti)) {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string baglantiAdresi = @"Data Source=ArsivIhaleDB.sqlite;Version=3;";

            using (SQLiteConnection baglanti = new SQLiteConnection(baglantiAdresi))
            {
                try {
                    baglanti.Open();

                    string sorguSQL = "SELECT YetkiTuru FROM Kullanicilar WHERE KullaniciAdi = @kullanici AND Sifre = @sifre";

                    using (SQLiteCommand temp = new SQLiteCommand(sorguSQL, baglanti))
                    {
                        // textboxlardan gelen verileri parametrelere aktar
                        temp.Parameters.AddWithValue("@kullanici", txtKullaniciAdi.Text);
                        temp.Parameters.AddWithValue("@sifre", txtSifre.Text);

                        // Sorguyu çalýþtýr ve YetkiTuru oku
                        object giris = temp.ExecuteScalar();

                        if (giris != null)
                        {
                            // giris yaptiktan sonraki ekrana kullanýcý adýný yollamak için
                            AnaEkran anaEkran = new AnaEkran(txtKullaniciAdi.Text);
                            
                            anaEkran.Show(); // <- ana ekrani ac
                            this.Hide();    // <- giris ekranini gizle
                        }
                        else {
                            MessageBox.Show("Kullanýcý adý veya þifre hatalý.", "Uyarý");
                        }
                    }
                }
                catch (Exception hata) {
                    MessageBox.Show("Veritabaný baðlantý hatasý: " + hata.Message, "Hata");
                }
            }
        }
    }
}
