using System.Data;
using System.Data.SQLite;

// =// ==== EMAIL ATMAK ICIN: ====
using System.Net;
using System.Net.Mail;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class AnaEkran : Form
    {
        string aktifKullanici = "";

        public AnaEkran(string kullaniciAdi)
        {
            InitializeComponent();

            aktifKullanici = kullaniciAdi;

            this.Load += AnaEkran_Load;
            dataGridView1.CellContentClick += DataGridView1_CellContentClick;
        }

        // form açıldığında çalışacak olan load metodu
        private void AnaEkran_Load(object? sender, EventArgs e)
        {
            string baglantiAdresi = @"Data Source=ArsivIhaleDB.sqlite;Version=3;";

            using (SQLiteConnection baglanti = new SQLiteConnection(baglantiAdresi))
            {
                try
                {
                    baglanti.Open();

                    string kullaniciBilgi = "SELECT Ad, Soyad, TC, Email, Tel, Unvan, YetkiTuru FROM Kullanicilar WHERE KullaniciAdi = @kullanici";

                    using (SQLiteCommand deneme = new SQLiteCommand(kullaniciBilgi, baglanti))
                    {
                        deneme.Parameters.AddWithValue("@kullanici", aktifKullanici);

                        using (SQLiteDataReader kullaniciInfo = deneme.ExecuteReader())
                        {
                            if (kullaniciInfo.Read())
                            {
                                // ====== KULLANICI BILGILERI KISMI =====
                                txtAd.Text = kullaniciInfo["Ad"] != DBNull.Value ? kullaniciInfo["Ad"].ToString() : "";
                                txtSoyad.Text = kullaniciInfo["Soyad"] != DBNull.Value ? kullaniciInfo["Soyad"].ToString() : "";
                                txtTC.Text = kullaniciInfo["TC"] != DBNull.Value ? kullaniciInfo["TC"].ToString() : "";
                                txtEmail.Text = kullaniciInfo["Email"] != DBNull.Value ? kullaniciInfo["Email"].ToString() : "";
                                txtTel.Text = kullaniciInfo["Tel"] != DBNull.Value ? kullaniciInfo["Tel"].ToString() : "";
                                txtUnvan.Text = kullaniciInfo["Unvan"] != DBNull.Value ? kullaniciInfo["Unvan"].ToString() : "";

                                txtYetki.Text = kullaniciInfo["YetkiTuru"].ToString();
                                txtYetki.Enabled = false; // <- kullanici kendi yetkisini degistiremesin

                                // admin degilse bazi sekmeleri arayuzden kaldir
                                if (txtYetki.Text != "Admin")
                                {
                                    tabControl1.TabPages.Remove(tabIhaleEkle);
                                    tabControl1.TabPages.Remove(tabIhaleGuncelle);
                                    tabControl1.TabPages.Remove(tabKullaniciEkle);
                                }
                            }
                        }
                    }
                }
                catch (Exception hata)
                {
                    MessageBox.Show("Kullanıcı bilgileri çekilirken bir hata oluştu.\n" + hata.Message, "Hata");
                }


                // ===== IHALELERI CEKME BOLUMU BASLANGICI =====
                IhaleleriListele();
                // ===== IHALELERI CEKME BOLUMU BITISI =====


                // ===== IHALE GUNCELLEME KISMI =====
                string ihaleCmbSorgu = "SELECT IhaleID, IhaleNo || ' - ' || IhaleAdi AS IhaleGosterim FROM Ihaleler";
                using (SQLiteDataAdapter daCombo = new SQLiteDataAdapter(ihaleCmbSorgu, baglanti))
                {
                    DataTable dtCombo = new DataTable();
                    daCombo.Fill(dtCombo);
                    cmbGuncelleIhaleSec.DataSource = dtCombo;
                    cmbGuncelleIhaleSec.DisplayMember = "IhaleGosterim";
                    cmbGuncelleIhaleSec.ValueMember = "IhaleID";         // arka planda idyi tutar
                    cmbGuncelleIhaleSec.SelectedIndex = -1;              // acilista bos kutu
                }

                string kullaniciSorguGuncelle = "SELECT KullaniciID, Ad || ' ' || Soyad AS AdSoyad FROM Kullanicilar";
                using (SQLiteDataAdapter daGuncelle = new SQLiteDataAdapter(kullaniciSorguGuncelle, baglanti))
                {
                    // ----- muayene komisyonu -----
                    DataTable dtGuncelleM = new DataTable();
                    daGuncelle.Fill(dtGuncelleM);
                    clbGuncelleMKom.DataSource = dtGuncelleM;
                    clbGuncelleMKom.DisplayMember = "AdSoyad";
                    clbGuncelleMKom.ValueMember = "KullaniciID";

                    // ----- kontrol komisyonu -----
                    DataTable dtGuncelleK = new DataTable();
                    daGuncelle.Fill(dtGuncelleK);
                    clbGuncelleKKom.DataSource = dtGuncelleK;
                    clbGuncelleKKom.DisplayMember = "AdSoyad";
                    clbGuncelleKKom.ValueMember = "KullaniciID";
                }
                // ===== IHALE GUNCELLEME KISMI SONU =====


                // ===== IHALE EKLEME KISMINDA MUAYENE VE KONTROL TABLOLARI =====
                string kullaniciSorgu = "SELECT KullaniciID, Ad || ' ' || Soyad AS AdSoyad FROM Kullanicilar";

                using (SQLiteDataAdapter da = new SQLiteDataAdapter(kullaniciSorgu, baglanti))
                {
                    DataTable dtMuayene = new DataTable();
                    da.Fill(dtMuayene);
                    clbEkleMKom.DataSource = dtMuayene;
                    clbEkleMKom.DisplayMember = "AdSoyad";
                    clbEkleMKom.ValueMember = "KullaniciID";

                    DataTable dtKontrol = new DataTable();
                    da.Fill(dtKontrol);
                    clbEkleKKom.DataSource = dtKontrol;
                    clbEkleKKom.DisplayMember = "AdSoyad";
                    clbEkleKKom.ValueMember = "KullaniciID";
                }
                // ===== IHALE EKLEME KISMINDA MUAYENE VE KONTROL TABLOLARI SONU =====
            }
        }

        private void IhaleleriListele()
        {
            dataGridView1.Rows.Clear();

            string baglantiAdresi = @"Data Source=ArsivIhaleDB.sqlite;Version=3;";

            using (SQLiteConnection baglanti = new SQLiteConnection(baglantiAdresi))
            {
                try
                {
                    baglanti.Open();

                    string query = "";

                    if (txtYetki.Text == "Admin")
                    {
                        query = @"SELECT i.IhaleNo, i.IhaleAdi, 
                        GROUP_CONCAT(CASE WHEN ik.GorevTuru = 'Muayene' THEN k.Ad || ' ' || k.Soyad END) AS MuayeneKomisyonu,
                        GROUP_CONCAT(CASE WHEN ik.GorevTuru = 'Kontrol' THEN k.Ad || ' ' || k.Soyad END) AS KontrolKomisyonu,
                        i.IsinBitisTarihi, 'Belge Görüntüle' AS Dokuman
                    FROM Ihaleler i
                    LEFT JOIN Ihale_Komisyon ik ON i.IhaleID = ik.IhaleID
                    LEFT JOIN Kullanicilar k ON ik.KullaniciID = k.KullaniciID
                    WHERE 1=1 ";
                    }
                    else
                    {
                        query = @"SELECT i.IhaleNo, i.IhaleAdi, 
                        GROUP_CONCAT(CASE WHEN ik.GorevTuru = 'Muayene' THEN k.Ad || ' ' || k.Soyad END) AS MuayeneKomisyonu,
                        GROUP_CONCAT(CASE WHEN ik.GorevTuru = 'Kontrol' THEN k.Ad || ' ' || k.Soyad END) AS KontrolKomisyonu,
                        i.IsinBitisTarihi, 'Belge Görüntüle' AS Dokuman
                    FROM Ihaleler i
                    JOIN Ihale_Komisyon ik_yetki ON i.IhaleID = ik_yetki.IhaleID
                    LEFT JOIN Ihale_Komisyon ik ON i.IhaleID = ik.IhaleID
                    LEFT JOIN Kullanicilar k ON ik.KullaniciID = k.KullaniciID
                    WHERE ik_yetki.KullaniciID = (SELECT KullaniciID FROM Kullanicilar WHERE KullaniciAdi = @kullaniciAdi) ";
                    }

                    if (chkDevamEdenler.Checked)
                    {
                        query += " AND i.IsinBitisTarihi >= date('now', 'localtime')";
                    }

                    query += " GROUP BY i.IhaleID";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, baglanti))
                    {
                        if (txtYetki.Text != "Admin")
                        {
                            cmd.Parameters.AddWithValue("@kullaniciAdi", aktifKullanici);
                        }

                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string? ihaleNo = reader["IhaleNo"].ToString();
                                string? ihaleAdi = reader["IhaleAdi"].ToString();
                                string? muayeneKomisyonu = reader["MuayeneKomisyonu"].ToString();
                                string? kontrolKomisyonu = reader["KontrolKomisyonu"].ToString();
                                string? bitis = Convert.ToDateTime(reader["IsinBitisTarihi"]).ToShortDateString();
                                string arsivIhaleNo = (ihaleNo ?? "").Replace("/", "_");
                                string arsivKonum = @"C:\Arsiv";
                                string hucreYazi = "Belge yok";

                                if (System.IO.Directory.Exists(arsivKonum))
                                {
                                    string[] dokumanlar = System.IO.Directory.GetFiles(arsivKonum, arsivIhaleNo + "_*.pdf");

                                    if (dokumanlar.Length > 0)
                                    {
                                        List<string> dokumanAdlari = new List<string>();
                                        foreach (string dokuman in dokumanlar)
                                        {
                                            string sadeceAd = System.IO.Path.GetFileNameWithoutExtension(dokuman);
                                            string belgeTuru = sadeceAd.Replace(arsivIhaleNo + "_", "");
                                            dokumanAdlari.Add(belgeTuru);
                                        }
                                        hucreYazi = string.Join(", ", dokumanAdlari);
                                    }
                                }

                                dataGridView1.Rows.Add(ihaleNo, ihaleAdi, muayeneKomisyonu, kontrolKomisyonu, bitis, hucreYazi);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("İhaleler listelenirken bir hata oluştu:\n" + ex.Message, "Hata");
                }
            }
        }




        // ===== PDF AÇMA =====
        // tabloda bir hucreye tiıklandiginda tetiklenen kod blogu: 
        private void DataGridView1_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            // gecerli bir satir ve dokuman sutunu olmasi kosulu:
            if (e.RowIndex >= 0 && dataGridView1.Columns[e.ColumnIndex].Name == "colDokuman")
            {
                string? hucreIcerik = dataGridView1.Rows[e.RowIndex].Cells["colDokuman"].Value.ToString();

                if (hucreIcerik == "Belge yok")
                {
                    MessageBox.Show("Sistemde bu ihaleye ait bir belge yok.", "Bilgi");
                    return;
                }

                string? ihaleNo = dataGridView1.Rows[e.RowIndex].Cells["colIhaleNo"].Value.ToString();
                string dosyaIhaleNo = ihaleNo.Replace("/", "_");
                string arsivKonum = @"C:\Arsiv";

                if (System.IO.Directory.Exists(arsivKonum))
                {
                    string[] dosyalar = System.IO.Directory.GetFiles(arsivKonum, dosyaIhaleNo + "_*.pdf");
                    foreach (string dosya in dosyalar)
                    {
                        try
                        {
                            // dosyayi varsayilan okuyucuyla ac:
                            var islem = new System.Diagnostics.ProcessStartInfo()
                            {
                                FileName = dosya,
                                UseShellExecute = true
                            };
                            System.Diagnostics.Process.Start(islem);
                        }
                        catch (Exception hata)
                        {
                            MessageBox.Show("Belge açılırken bir sorun oluştu: " + hata.Message, "Hata");
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Dosya bulunamadı.\nDosyayı bu adrese eklediğinize emin olun: " + arsivKonum, "Dosya bulunamadı");
                }

            }
        }

        // ===== EMAIL YOLLAMAK ICIN OLAN KISIM
        private void timer1_Tick(object? sender, EventArgs e)
        {
            timer1.Stop();

            string baglantiAdr = @"Data Source=ArsivIhaleDB.sqlite;Version=3;";

            using (SQLiteConnection baglanti = new SQLiteConnection(baglantiAdr))
            {
                try
                {
                    baglanti.Open();

                    string emailSorgu = @"
                        SELECT 
                            i.IhaleNo, 
                            i.IhaleAdi, 
                            i.IsinBitisTarihi,
                            IFNULL((SELECT GROUP_CONCAT(k.Email, ',') FROM Ihale_Komisyon ik JOIN Kullanicilar k ON ik.KullaniciID = k.KullaniciID WHERE ik.IhaleID = i.IhaleID AND ik.GorevTuru = 'Kontrol'), '') AS KontrolMailleri,
                            IFNULL((SELECT GROUP_CONCAT(k.Email, ',') FROM Ihale_Komisyon ik JOIN Kullanicilar k ON ik.KullaniciID = k.KullaniciID WHERE ik.IhaleID = i.IhaleID AND ik.GorevTuru = 'Muayene'), '') AS MuayeneMailleri
                        FROM Ihaleler i
                        WHERE IsinBitisTarihi = date('now', 'localtime', '+90 days')";

                    using (SQLiteCommand sqlCom = new SQLiteCommand(emailSorgu, baglanti))
                    {
                        using (SQLiteDataReader readData = sqlCom.ExecuteReader())
                        {
                            while (readData.Read())
                            {
                                string? ihaleNo = readData["IhaleNo"].ToString();
                                string? ihaleAdi = readData["IhaleAdi"].ToString();
                                string? bitisTarihi = Convert.ToDateTime(readData["IsinBitisTarihi"]).ToShortDateString();
                                string? kontrolEmail = readData["KontrolMailleri"].ToString();
                                string? muayeneEmail = readData["MuayeneMailleri"].ToString();

                                // ===== KONTROL KOMISYONUNA GÖNDERİLECEK EMAILLER =====
                                if (!string.IsNullOrEmpty(kontrolEmail))
                                {
                                    using (MailMessage mesaj = new MailMessage())
                                    {
                                        mesaj.From = new MailAddress("EMAIL ADRESI BURAYA", "İhale Takip Sistemi");

                                        // virgulle ayrılmış emailleri ekle
                                        foreach (var mail in kontrolEmail.Split(','))
                                        {
                                            mesaj.To.Add(mail.Trim());
                                        }

                                        mesaj.Subject = $"DİKKAT: {ihaleNo} Nolu İhalenin Bitişine 3 Ay Kaldı!";
                                        mesaj.Body = $"Sayın Komisyon Üyesi,\n\nKontrol komisyonunda görevli olduğunuz '{ihaleAdi}' ({ihaleNo}) isimli ihalenin iş bitiş tarihine ({bitisTarihi}) 90 gün kalmıştır.\n\nGereğini bilgilerinize arz ederiz.\n\n- Sistem Yöneticisi";

                                        using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                                        {
                                            smtp.Credentials = new NetworkCredential("EMAIL ADRESI BURAYA", "KOD BURAYA");
                                            smtp.EnableSsl = true;
                                            smtp.Send(mesaj);
                                        }
                                    }
                                }

                                // ===== MUAYENE KOMISYONUNA GONDERİLECEK EMAILLER =====
                                if (!string.IsNullOrEmpty(muayeneEmail))
                                {
                                    using (MailMessage mesaj = new MailMessage())
                                    {
                                        mesaj.From = new MailAddress("EMAIL ADRESI BURAYA", "İhale Takip Sistemi");

                                        foreach (var mail in muayeneEmail.Split(','))
                                        {
                                            mesaj.To.Add(mail.Trim());
                                        }

                                        mesaj.Subject = $"DİKKAT: {ihaleNo} Nolu İhalenin Bitişine 3 Ay Kaldı!";
                                        mesaj.Body = $"Sayın Komisyon Üyesi,\n\nMuayene komisyonunda görevli olduğunuz '{ihaleAdi}' ({ihaleNo}) isimli ihalenin bitiş tarihine ({bitisTarihi}) 90 gün kalmıştır.\n\nGereğini bilgilerinize arz ederiz.\n\n- Sistem Yöneticisi";

                                        using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                                        {
                                            smtp.Credentials = new NetworkCredential("EMAIL ADRESI BURAYA", "KOD BURAYA");
                                            smtp.EnableSsl = true;
                                            smtp.Send(mesaj);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception hata)
                {
                    MessageBox.Show("email gönderilemedi:\n" + hata.Message);
                }
                finally
                {
                    // timer1.Start(); 
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string baglantiAdresi = @"Data Source=ArsivIhaleDB.sqlite;Version=3;";

            using (SQLiteConnection baglanti = new SQLiteConnection(baglantiAdresi))
            {
                try
                {
                    baglanti.Open();

                    string guncellemeSorgu = @"
                    UPDATE Kullanicilar
                    SET Ad = @ad,
                        Soyad = @soyad,
                        TC = @tc,
                        Email = @email,
                        Tel = @tel,
                        Unvan = @unvan
                    WHERE KullaniciAdi = @kullaniciAdi";

                    using (SQLiteCommand cmd = new SQLiteCommand(guncellemeSorgu, baglanti))
                    {
                        cmd.Parameters.AddWithValue("@ad", txtAd.Text);
                        cmd.Parameters.AddWithValue("@soyad", txtSoyad.Text);
                        cmd.Parameters.AddWithValue("@tc", txtTC.Text);
                        cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                        cmd.Parameters.AddWithValue("@tel", txtTel.Text);
                        cmd.Parameters.AddWithValue("@unvan", txtUnvan.Text);
                        cmd.Parameters.AddWithValue("@kullaniciAdi", aktifKullanici);

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Bilgileriniz başarıyla güncellendi.", "Güncelleme başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Bilgiler güncellenirken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnIhaleEkleKaydet_Click(object sender, EventArgs e)
        {
            string baglantiAdresi = @"Data Source=ArsivIhaleDB.sqlite;Version=3;";

            using (SQLiteConnection baglanti = new SQLiteConnection(baglantiAdresi))
            {
                try
                {
                    baglanti.Open();

                    string ihaleEklemeSorgusu = @"INSERT INTO Ihaleler (IhaleNo, IhaleAdi, IsinBitisTarihi) VALUES (@ihaleNo, @ihaleAdi, @bitisTarihi); SELECT last_insert_rowid();";

                    using (SQLiteCommand cmd = new SQLiteCommand(ihaleEklemeSorgusu, baglanti))
                    {
                        cmd.Parameters.AddWithValue("@ihaleNo", txtEkleIhaleNo.Text);
                        cmd.Parameters.AddWithValue("@ihaleAdi", txtEkleIhaleAdi.Text);
                        cmd.Parameters.AddWithValue("@bitisTarihi", dtpEkleBitisTarihi.Value.ToString("yyyy-MM-dd"));

                        int yeniIhaleID = Convert.ToInt32(cmd.ExecuteScalar());

                        foreach (DataRowView secilenKisi in clbEkleMKom.CheckedItems)
                        {
                            int kID = Convert.ToInt32(secilenKisi["KullaniciID"]);
                            string mSorgu = "INSERT INTO Ihale_Komisyon (IhaleID, KullaniciID, GorevTuru) VALUES (@ihaleID, @kullaniciID, 'Muayene')";
                            using (SQLiteCommand mCmd = new SQLiteCommand(mSorgu, baglanti))
                            {
                                mCmd.Parameters.AddWithValue("@ihaleID", yeniIhaleID);
                                mCmd.Parameters.AddWithValue("@kullaniciID", kID);
                                mCmd.ExecuteNonQuery();
                            }
                        }

                        foreach (DataRowView secilenKisi in clbEkleKKom.CheckedItems)
                        {
                            int kID = Convert.ToInt32(secilenKisi["KullaniciID"]);
                            string kSorgu = "INSERT INTO Ihale_Komisyon (IhaleID, KullaniciID, GorevTuru) VALUES (@ihaleID, @kullaniciID, 'Kontrol')";
                            using (SQLiteCommand kCmd = new SQLiteCommand(kSorgu, baglanti))
                            {
                                kCmd.Parameters.AddWithValue("@ihaleID", yeniIhaleID);
                                kCmd.Parameters.AddWithValue("@kullaniciID", kID);
                                kCmd.ExecuteNonQuery();
                            }
                        }

                        MessageBox.Show("Yeni ihale sisteme eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        txtEkleIhaleNo.Clear();
                        txtEkleIhaleAdi.Clear();
                        dtpEkleBitisTarihi.Value = DateTime.Now;

                        for (int i = 0; i < clbEkleMKom.Items.Count; i++) clbEkleMKom.SetItemChecked(i, false);
                        for (int i = 0; i < clbEkleKKom.Items.Count; i++) clbEkleKKom.SetItemChecked(i, false);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("İhale eklenirken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void chkDevamEdenler_CheckedChanged(object sender, EventArgs e)
        {
            IhaleleriListele();
        }

        private void cmbGuncelleIhaleSec_SelectedIndexChanged(object sender, EventArgs e)
        {
            // program ilk acildiginda bir ihale secilmediyse hata vermesini engelle
            if (cmbGuncelleIhaleSec.SelectedIndex == -1 || cmbGuncelleIhaleSec.SelectedValue == null)
                return;

            int secilenIhaleID;
            if (!int.TryParse(cmbGuncelleIhaleSec.SelectedValue.ToString(), out secilenIhaleID))
                return;

            string baglantiAdresi = @"Data Source=ArsivIhaleDB.sqlite;Version=3;";

            using (SQLiteConnection baglanti = new SQLiteConnection(baglantiAdresi))
            {
                try
                {
                    baglanti.Open();

                    string ihaleSorgu = "SELECT IhaleNo, IhaleAdi, IsinBitisTarihi FROM Ihaleler WHERE IhaleID = @id";
                    using (SQLiteCommand cmd = new SQLiteCommand(ihaleSorgu, baglanti))
                    {
                        cmd.Parameters.AddWithValue("@id", secilenIhaleID);
                        using (SQLiteDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                txtGuncelleIhaleNo.Text = dr["IhaleNo"].ToString();
                                txtGuncelleIhaleAdi.Text = dr["IhaleAdi"].ToString();
                                dtpGuncelleBitis.Value = Convert.ToDateTime(dr["IsinBitisTarihi"]);
                            }
                        }
                    }

                    // varsa eski tikleri kaldir
                    for (int i = 0; i < clbGuncelleMKom.Items.Count; i++)
                        clbGuncelleMKom.SetItemChecked(i, false);
                    for (int i = 0; i < clbGuncelleKKom.Items.Count; i++)
                        clbGuncelleKKom.SetItemChecked(i, false);

                    string komisyonSorgu = "SELECT KullaniciID, GorevTuru FROM Ihale_Komisyon WHERE IhaleID = @id";
                    using (SQLiteCommand cmdKom = new SQLiteCommand(komisyonSorgu, baglanti))
                    {
                        cmdKom.Parameters.AddWithValue("@id", secilenIhaleID);

                        using (SQLiteDataReader drKom = cmdKom.ExecuteReader())
                        {
                            while (drKom.Read())
                            {
                                int kullaniciID = Convert.ToInt32(drKom["KullaniciID"]);
                                string gorev = drKom["GorevTuru"].ToString();

                                // ----- muayene komisyonundaysa -----
                                if (gorev == "Muayene")
                                {
                                    for (int i = 0; i < clbGuncelleMKom.Items.Count; i++)
                                    {
                                        DataRowView row = (DataRowView)clbGuncelleMKom.Items[i];
                                        if (Convert.ToInt32(row["KullaniciID"]) == kullaniciID)
                                            clbGuncelleMKom.SetItemChecked(i, true);
                                    }
                                }
                                // ----- kontrol komisyonundaysa -----
                                else if (gorev == "Kontrol")
                                {
                                    for (int i = 0; i < clbGuncelleKKom.Items.Count; i++)
                                    {
                                        DataRowView row = (DataRowView)clbGuncelleKKom.Items[i];
                                        if (Convert.ToInt32(row["KullaniciID"]) == kullaniciID)
                                            clbGuncelleKKom.SetItemChecked(i, true);
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("İhale güncelleme ekranında bilgiler çekilirken bir hata oluştu: " + ex.Message, "Hata");
                }
            }

            // ----- olan belgeleri listboxa cekme -----
            lstGuncelleDokumanlar.Items.Clear();
            string temizNo = txtGuncelleIhaleNo.Text.Replace("/", "_");
            string arsivYolu = @"C:\Arsiv";

            if (System.IO.Directory.Exists(arsivYolu))
            {
                string[] dosyalar = System.IO.Directory.GetFiles(arsivYolu, temizNo + "_*.pdf");
                foreach (string dosya in dosyalar)
                {
                    string sadeceAd = System.IO.Path.GetFileNameWithoutExtension(dosya);
                    string tur = sadeceAd.Replace(temizNo + "_", "");
                    lstGuncelleDokumanlar.Items.Add(tur);
                }
            }
        }

        private void btnIhaleGuncelle_Click(object sender, EventArgs e)
        {
            if (cmbGuncelleIhaleSec.SelectedIndex == -1 || cmbGuncelleIhaleSec.SelectedValue == null)
            {
                MessageBox.Show("Güncellemek için önce listeden bir ihale seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int secilenIhaleID;
            if (!int.TryParse(cmbGuncelleIhaleSec.SelectedValue.ToString(), out secilenIhaleID)) return;

            string baglantiAdresi = @"Data Source=ArsivIhaleDB.sqlite;Version=3;";

            using (SQLiteConnection baglanti = new SQLiteConnection(baglantiAdresi))
            {
                try
                {
                    baglanti.Open();

                    // ----- eski ihale bilgilerini guncelle -----
                    string updateIhale = "UPDATE Ihaleler SET IhaleNo = @ihaleNo, IhaleAdi = @ihaleAdi, IsinBitisTarihi = @bitis WHERE IhaleID = @id";
                    using (SQLiteCommand cmd = new SQLiteCommand(updateIhale, baglanti))
                    {
                        cmd.Parameters.AddWithValue("@ihaleNo", txtGuncelleIhaleNo.Text);
                        cmd.Parameters.AddWithValue("@ihaleAdi", txtGuncelleIhaleAdi.Text);
                        cmd.Parameters.AddWithValue("@bitis", dtpGuncelleBitis.Value.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@id", secilenIhaleID);
                        cmd.ExecuteNonQuery();
                    }

                    // ----- eski komisyonlari sil -----
                    string deleteKomisyon = "DELETE FROM Ihale_Komisyon WHERE IhaleID = @id";
                    using (SQLiteCommand cmdDel = new SQLiteCommand(deleteKomisyon, baglanti))
                    {
                        cmdDel.Parameters.AddWithValue("@id", secilenIhaleID);
                        cmdDel.ExecuteNonQuery();
                    }

                    // ----- yeni komisyonlari ekle -----
                    foreach (DataRowView secilenKisi in clbGuncelleMKom.CheckedItems)
                    {
                        int kID = Convert.ToInt32(secilenKisi["KullaniciID"]);
                        string mSorgu = "INSERT INTO Ihale_Komisyon (IhaleID, KullaniciID, GorevTuru) VALUES (@ihaleID, @kullaniciID, 'Muayene')";
                        using (SQLiteCommand mCmd = new SQLiteCommand(mSorgu, baglanti))
                        {
                            mCmd.Parameters.AddWithValue("@ihaleID", secilenIhaleID);
                            mCmd.Parameters.AddWithValue("@kullaniciID", kID);
                            mCmd.ExecuteNonQuery();
                        }
                    }
                    foreach (DataRowView secilenKisi in clbGuncelleKKom.CheckedItems)
                    {
                        int kID = Convert.ToInt32(secilenKisi["KullaniciID"]);
                        string kSorgu = "INSERT INTO Ihale_Komisyon (IhaleID, KullaniciID, GorevTuru) VALUES (@ihaleID, @kullaniciID, 'Kontrol')";
                        using (SQLiteCommand kCmd = new SQLiteCommand(kSorgu, baglanti))
                        {
                            kCmd.Parameters.AddWithValue("@ihaleID", secilenIhaleID);
                            kCmd.Parameters.AddWithValue("@kullaniciID", kID);
                            kCmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("İhale bilgileri başarıyla güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    IhaleleriListele();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("İhale güncellenirken bir hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // ^ sayfa degistirildiginde ihale guncelleme ekranindaki bilgileri silmek icin 

            if (tabControl1.SelectedTab == tabIhaleGuncelle)
            {
                // ----- combobox hicbir sey secilmemis duruma getir -----
                cmbGuncelleIhaleSec.SelectedIndex = -1;

                // ----- textbox temizle -----
                txtGuncelleIhaleNo.Clear();
                txtGuncelleIhaleAdi.Clear();

                // ----- tarihi sifirla ------
                dtpGuncelleBitis.Value = DateTime.Now;

                // ----- komisyon listelerindeki tikleri kaldir -----
                for (int i = 0; i < clbGuncelleMKom.Items.Count; i++) clbGuncelleMKom.SetItemChecked(i, false);
                for (int i = 0; i < clbGuncelleKKom.Items.Count; i++) clbGuncelleKKom.SetItemChecked(i, false);
            }
        }

        private void PdfKopyalaKaydet(string ihaleNo, string dokumanTuru)
        {
            if (string.IsNullOrWhiteSpace(dokumanTuru))
            {
                MessageBox.Show("Lütfen belge türünü giriniz (Örn: Sözleşme, Tutanak vb.).", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "PDF Dosyaları (*.pdf)|*.pdf";
                ofd.Title = "PDF Belgesi Seçin";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string arsivKonum = @"C:\Arsiv";
                        if (!System.IO.Directory.Exists(arsivKonum))
                        {
                            System.IO.Directory.CreateDirectory(arsivKonum);
                        }

                        // ihale numarasindaki / isaretlerini _ yap
                        string temizIhaleNo = ihaleNo.Replace("/", "_");
                        string yeniDosyaAdi = $"{temizIhaleNo}_{dokumanTuru.Trim()}.pdf";
                        string hedefYol = System.IO.Path.Combine(arsivKonum, yeniDosyaAdi);

                        // dosyayi C:\Arsiv klasorune kopyala
                        System.IO.File.Copy(ofd.FileName, hedefYol, true);

                        MessageBox.Show($"'{dokumanTuru}' belgesi başarıyla arşiv klasörüne eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("PDF kopyalanırken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnEklePdfSec_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEkleIhaleNo.Text))
            {
                MessageBox.Show("Lütfen önce ihale numarasını girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PdfKopyalaKaydet(txtEkleIhaleNo.Text, txtEkleDokumanTuru.Text);
            txtEkleDokumanTuru.Clear();
        }

        private void btnGuncellePdfSec_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtGuncelleIhaleNo.Text))
            {
                MessageBox.Show("Lütfen önce bir ihale seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PdfKopyalaKaydet(txtGuncelleIhaleNo.Text, txtGuncelleDokumanAdi.Text);
            txtGuncelleDokumanAdi.Clear();

            // ListBox'ı ve Ana Tabloyu Yenile
            IhaleleriListele();
        }

        private void btnGuncellePdfSil_Click(object sender, EventArgs e)
        {
            if (lstGuncelleDokumanlar.SelectedItem == null)
            {
                MessageBox.Show("Lütfen silmek istediğiniz dokümanı listeden seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string secilenDokuman = lstGuncelleDokumanlar.SelectedItem.ToString() ?? "";
            string temizNo = txtGuncelleIhaleNo.Text.Replace("/", "_");
            string silinecekDosya = $@"C:\Arsiv\{temizNo}_{secilenDokuman}.pdf";

            if (System.IO.File.Exists(silinecekDosya))
            {
                DialogResult onay = MessageBox.Show($"'{secilenDokuman}' belgesini arşivden silmek istediğinize emin misiniz?", "Belge Silme", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (onay == DialogResult.Yes)
                {
                    System.IO.File.Delete(silinecekDosya);
                    MessageBox.Show("Doküman başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Ekranı ve ana tabloyu güncelle
                    lstGuncelleDokumanlar.Items.Remove(secilenDokuman);
                    IhaleleriListele();
                }
            }
        }

        private void btnIhaleSil_Click(object sender, EventArgs e)
        {
            if (cmbGuncelleIhaleSec.SelectedIndex == -1 || cmbGuncelleIhaleSec.SelectedValue == null)
            {
                MessageBox.Show("Lütfen silinecek ihaleyi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult onay = MessageBox.Show("Seçili ihaleyi ve ihaleye ait tüm dokümanları silmek istediğinize emin misiniz?",
                                                "İhale Silme Onayı",
                                                MessageBoxButtons.YesNo,
                                                MessageBoxIcon.Question);

            if (onay == DialogResult.Yes)
            {
                int secilenIhaleID = Convert.ToInt32(cmbGuncelleIhaleSec.SelectedValue);
                string temizIhaleNo = txtGuncelleIhaleNo.Text.Replace("/", "_");

                string baglantiAdresi = @"Data Source=ArsivIhaleDB.sqlite;Version=3;";
                using (SQLiteConnection baglanti = new SQLiteConnection(baglantiAdresi))
                {
                    try
                    {
                        baglanti.Open();

                        // ----- veritabanindan komisyonu sil -----
                        string sqlKomisyon = "DELETE FROM Ihale_Komisyon WHERE IhaleID = @id";
                        using (SQLiteCommand cmdK = new SQLiteCommand(sqlKomisyon, baglanti))
                        {
                            cmdK.Parameters.AddWithValue("@id", secilenIhaleID);
                            cmdK.ExecuteNonQuery();
                        }

                        // ----- veritabanindan ihaleyi sil -----
                        string sqlIhale = "DELETE FROM Ihaleler WHERE IhaleID = @id";
                        using (SQLiteCommand cmdI = new SQLiteCommand(sqlIhale, baglanti))
                        {
                            cmdI.Parameters.AddWithValue("@id", secilenIhaleID);
                            cmdI.ExecuteNonQuery();
                        }

                        // ----- arsiv klasorundeki pdfleri sil -----
                        string arsivKonum = @"C:\Arsiv";
                        if (System.IO.Directory.Exists(arsivKonum))
                        {
                            string[] dosyalar = System.IO.Directory.GetFiles(arsivKonum, temizIhaleNo + "_*.pdf");
                            foreach (string dosya in dosyalar)
                            {
                                if (System.IO.File.Exists(dosya))
                                {
                                    System.IO.File.Delete(dosya);
                                }
                            }
                        }

                        MessageBox.Show("İhale ve ihaleye ait tüm dokümanlar silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // ----- ekranı temizle ve ana tabloyu guncelle -----
                        txtGuncelleIhaleNo.Clear();
                        txtGuncelleIhaleAdi.Clear();
                        lstGuncelleDokumanlar.Items.Clear();
                        cmbGuncelleIhaleSec.SelectedIndex = -1;
                        IhaleleriListele();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Silme işlemi sırasında bir hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnEkleKullanici_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEkleKullaniciAdi.Text) || string.IsNullOrWhiteSpace(txtEkleSifre.Text)) {
                MessageBox.Show("Kullanıcı adı ve şifre boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string baglantiAdresi = @"Data Source=ArsivIhaleDB.sqlite;Version=3;";

            using (System.Data.SQLite.SQLiteConnection baglanti = new System.Data.SQLite.SQLiteConnection(baglantiAdresi))
            {
                try
                {
                    baglanti.Open();

                    string sql = @"INSERT INTO Kullanicilar (KullaniciAdi, Sifre, Ad, Soyad, TC, Email, Tel, Unvan, YetkiTuru) 
                       VALUES (@kAdi, @sifre, @ad, @soyad, @tc, @email, @tel, @unvan, @yetki)";

                    using (System.Data.SQLite.SQLiteCommand cmd = new System.Data.SQLite.SQLiteCommand(sql, baglanti))
                    {
                        cmd.Parameters.AddWithValue("@kAdi", txtEkleKullaniciAdi.Text.Trim());
                        cmd.Parameters.AddWithValue("@sifre", txtEkleSifre.Text);
                        cmd.Parameters.AddWithValue("@ad", txtEkleAd.Text);
                        cmd.Parameters.AddWithValue("@soyad", txtEkleSoyad.Text);
                        cmd.Parameters.AddWithValue("@tc", txtEkleTc.Text);
                        cmd.Parameters.AddWithValue("@email", txtEkleEmail.Text);
                        cmd.Parameters.AddWithValue("@tel", txtEkleTel.Text);
                        cmd.Parameters.AddWithValue("@unvan", txtEkleUnvan.Text);

                        cmd.Parameters.AddWithValue("@yetki", cmbEkleYetki.SelectedItem?.ToString() ?? "Normal");

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Yeni kullanıcı sisteme başarıyla eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        txtEkleKullaniciAdi.Clear();
                        txtEkleSifre.Clear();
                        txtEkleAd.Clear();
                        txtEkleSoyad.Clear();
                        txtEkleTc.Clear();
                        txtEkleEmail.Clear();
                        txtEkleTel.Clear();
                        txtEkleUnvan.Clear();
                        cmbEkleYetki.SelectedIndex = -1;
                    }
                }
                catch (Exception ex) {
                    MessageBox.Show("Kullanıcı eklenirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}