namespace WinFormsApp1
{
    partial class AnaEkran
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            dataGridView1 = new DataGridView();
            colIhaleNo = new DataGridViewTextBoxColumn();
            colIhaleAdı = new DataGridViewTextBoxColumn();
            colMuayeneKomisyonu = new DataGridViewTextBoxColumn();
            colKontrolKomisyonu = new DataGridViewTextBoxColumn();
            colIsinBitisi = new DataGridViewTextBoxColumn();
            colDokuman = new DataGridViewTextBoxColumn();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            txtAd = new TextBox();
            txtSoyad = new TextBox();
            txtTC = new TextBox();
            txtEmail = new TextBox();
            txtTel = new TextBox();
            txtUnvan = new TextBox();
            txtYetki = new TextBox();
            button1 = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            tabControl1 = new TabControl();
            tabIhaleBilgi = new TabPage();
            chkDevamEdenler = new CheckBox();
            tabKullaniciBilgi = new TabPage();
            label31 = new Label();
            tabIhaleGuncelle = new TabPage();
            label23 = new Label();
            label22 = new Label();
            btnIhaleSil = new Button();
            btnGuncellePdfSec = new Button();
            txtGuncelleDokumanAdi = new TextBox();
            label21 = new Label();
            label20 = new Label();
            btnGuncellePdfSil = new Button();
            lstGuncelleDokumanlar = new ListBox();
            btnIhaleGuncelle = new Button();
            label16 = new Label();
            dtpGuncelleBitis = new DateTimePicker();
            clbGuncelleMKom = new CheckedListBox();
            label13 = new Label();
            cmbGuncelleIhaleSec = new ComboBox();
            clbGuncelleKKom = new CheckedListBox();
            txtGuncelleIhaleAdi = new TextBox();
            label15 = new Label();
            txtGuncelleIhaleNo = new TextBox();
            label14 = new Label();
            tabIhaleEkle = new TabPage();
            label19 = new Label();
            btnEklePdfSec = new Button();
            txtEkleDokumanTuru = new TextBox();
            label18 = new Label();
            label17 = new Label();
            txtEkleIhaleNo = new TextBox();
            btnIhaleEkleKaydet = new Button();
            label12 = new Label();
            label11 = new Label();
            clbEkleKKom = new CheckedListBox();
            clbEkleMKom = new CheckedListBox();
            dtpEkleBitisTarihi = new DateTimePicker();
            label10 = new Label();
            label2 = new Label();
            txtEkleIhaleAdi = new TextBox();
            label1 = new Label();
            tabKullaniciEkle = new TabPage();
            cmbEkleYetki = new ComboBox();
            label33 = new Label();
            txtEkleSifre = new TextBox();
            label34 = new Label();
            txtEkleKullaniciAdi = new TextBox();
            label32 = new Label();
            txtEkleEmail = new TextBox();
            btnEkleKullanici = new Button();
            label24 = new Label();
            label26 = new Label();
            txtEkleSoyad = new TextBox();
            label25 = new Label();
            txtEkleUnvan = new TextBox();
            label30 = new Label();
            txtEkleTel = new TextBox();
            label29 = new Label();
            txtEkleAd = new TextBox();
            label28 = new Label();
            txtEkleTc = new TextBox();
            label27 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            tabControl1.SuspendLayout();
            tabIhaleBilgi.SuspendLayout();
            tabKullaniciBilgi.SuspendLayout();
            tabIhaleGuncelle.SuspendLayout();
            tabIhaleEkle.SuspendLayout();
            tabKullaniciEkle.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { colIhaleNo, colIhaleAdı, colMuayeneKomisyonu, colKontrolKomisyonu, colIsinBitisi, colDokuman });
            dataGridView1.Location = new Point(0, 31);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(1007, 390);
            dataGridView1.TabIndex = 0;
            // 
            // colIhaleNo
            // 
            colIhaleNo.HeaderText = "İhale No";
            colIhaleNo.Name = "colIhaleNo";
            // 
            // colIhaleAdı
            // 
            colIhaleAdı.HeaderText = "İhale Adı";
            colIhaleAdı.Name = "colIhaleAdı";
            colIhaleAdı.Width = 200;
            // 
            // colMuayeneKomisyonu
            // 
            colMuayeneKomisyonu.HeaderText = "Muayene Komisyonu";
            colMuayeneKomisyonu.Name = "colMuayeneKomisyonu";
            colMuayeneKomisyonu.Width = 200;
            // 
            // colKontrolKomisyonu
            // 
            colKontrolKomisyonu.HeaderText = "Kontrol Komisyonu";
            colKontrolKomisyonu.Name = "colKontrolKomisyonu";
            colKontrolKomisyonu.Width = 200;
            // 
            // colIsinBitisi
            // 
            colIsinBitisi.HeaderText = "İşin Bitişi";
            colIsinBitisi.Name = "colIsinBitisi";
            colIsinBitisi.Width = 150;
            // 
            // colDokuman
            // 
            colDokuman.HeaderText = "Dökümanlar";
            colDokuman.Name = "colDokuman";
            colDokuman.Width = 120;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(79, 47);
            label3.Name = "label3";
            label3.Size = new Size(28, 15);
            label3.TabIndex = 3;
            label3.Text = "Adı:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(62, 76);
            label4.Name = "label4";
            label4.Size = new Size(45, 15);
            label4.TabIndex = 4;
            label4.Text = "Soyadı:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(57, 108);
            label5.Name = "label5";
            label5.Size = new Size(50, 15);
            label5.TabIndex = 5;
            label5.Text = "T.C. No:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(27, 137);
            label6.Name = "label6";
            label6.Size = new Size(80, 15);
            label6.TabIndex = 6;
            label6.Text = "E-Mail Adresi:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(57, 166);
            label7.Name = "label7";
            label7.Size = new Size(50, 15);
            label7.TabIndex = 7;
            label7.Text = "Cep No:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(60, 195);
            label8.Name = "label8";
            label8.Size = new Size(47, 15);
            label8.TabIndex = 8;
            label8.Text = "Ünvanı:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(72, 224);
            label9.Name = "label9";
            label9.Size = new Size(35, 15);
            label9.TabIndex = 9;
            label9.Text = "Yetki:";
            // 
            // txtAd
            // 
            txtAd.Location = new Point(113, 44);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(300, 23);
            txtAd.TabIndex = 10;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(113, 73);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(300, 23);
            txtSoyad.TabIndex = 11;
            // 
            // txtTC
            // 
            txtTC.Location = new Point(113, 105);
            txtTC.Name = "txtTC";
            txtTC.Size = new Size(300, 23);
            txtTC.TabIndex = 12;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(113, 134);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(300, 23);
            txtEmail.TabIndex = 13;
            // 
            // txtTel
            // 
            txtTel.Location = new Point(113, 163);
            txtTel.Name = "txtTel";
            txtTel.Size = new Size(300, 23);
            txtTel.TabIndex = 14;
            // 
            // txtUnvan
            // 
            txtUnvan.Location = new Point(113, 192);
            txtUnvan.Name = "txtUnvan";
            txtUnvan.Size = new Size(300, 23);
            txtUnvan.TabIndex = 15;
            // 
            // txtYetki
            // 
            txtYetki.Location = new Point(113, 221);
            txtYetki.Name = "txtYetki";
            txtYetki.Size = new Size(300, 23);
            txtYetki.TabIndex = 16;
            // 
            // button1
            // 
            button1.Location = new Point(113, 262);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 17;
            button1.Text = "Kaydet";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 500;
            timer1.Tick += timer1_Tick;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabIhaleBilgi);
            tabControl1.Controls.Add(tabKullaniciBilgi);
            tabControl1.Controls.Add(tabIhaleGuncelle);
            tabControl1.Controls.Add(tabIhaleEkle);
            tabControl1.Controls.Add(tabKullaniciEkle);
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1015, 449);
            tabControl1.TabIndex = 18;
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
            // 
            // tabIhaleBilgi
            // 
            tabIhaleBilgi.Controls.Add(chkDevamEdenler);
            tabIhaleBilgi.Controls.Add(dataGridView1);
            tabIhaleBilgi.Location = new Point(4, 24);
            tabIhaleBilgi.Name = "tabIhaleBilgi";
            tabIhaleBilgi.Padding = new Padding(3);
            tabIhaleBilgi.Size = new Size(1007, 421);
            tabIhaleBilgi.TabIndex = 0;
            tabIhaleBilgi.Text = "İhale Bilgileri";
            tabIhaleBilgi.UseVisualStyleBackColor = true;
            // 
            // chkDevamEdenler
            // 
            chkDevamEdenler.AutoSize = true;
            chkDevamEdenler.Location = new Point(6, 6);
            chkDevamEdenler.Name = "chkDevamEdenler";
            chkDevamEdenler.Size = new Size(214, 19);
            chkDevamEdenler.TabIndex = 1;
            chkDevamEdenler.Text = "Sadece devam eden ihaleleri göster.";
            chkDevamEdenler.UseVisualStyleBackColor = true;
            chkDevamEdenler.CheckedChanged += chkDevamEdenler_CheckedChanged;
            // 
            // tabKullaniciBilgi
            // 
            tabKullaniciBilgi.Controls.Add(label31);
            tabKullaniciBilgi.Controls.Add(txtEmail);
            tabKullaniciBilgi.Controls.Add(label6);
            tabKullaniciBilgi.Controls.Add(button1);
            tabKullaniciBilgi.Controls.Add(label7);
            tabKullaniciBilgi.Controls.Add(label3);
            tabKullaniciBilgi.Controls.Add(txtTel);
            tabKullaniciBilgi.Controls.Add(txtAd);
            tabKullaniciBilgi.Controls.Add(txtTC);
            tabKullaniciBilgi.Controls.Add(txtYetki);
            tabKullaniciBilgi.Controls.Add(label5);
            tabKullaniciBilgi.Controls.Add(label9);
            tabKullaniciBilgi.Controls.Add(label8);
            tabKullaniciBilgi.Controls.Add(label4);
            tabKullaniciBilgi.Controls.Add(txtUnvan);
            tabKullaniciBilgi.Controls.Add(txtSoyad);
            tabKullaniciBilgi.Location = new Point(4, 24);
            tabKullaniciBilgi.Name = "tabKullaniciBilgi";
            tabKullaniciBilgi.Padding = new Padding(3);
            tabKullaniciBilgi.Size = new Size(1007, 421);
            tabKullaniciBilgi.TabIndex = 1;
            tabKullaniciBilgi.Text = "Kullanıcı Bilgileri";
            tabKullaniciBilgi.UseVisualStyleBackColor = true;
            // 
            // label31
            // 
            label31.AutoSize = true;
            label31.Location = new Point(27, 12);
            label31.Name = "label31";
            label31.Size = new Size(155, 15);
            label31.TabIndex = 18;
            label31.Text = "Kullanıcı bilgilerini güncelle:";
            // 
            // tabIhaleGuncelle
            // 
            tabIhaleGuncelle.Controls.Add(label23);
            tabIhaleGuncelle.Controls.Add(label22);
            tabIhaleGuncelle.Controls.Add(btnIhaleSil);
            tabIhaleGuncelle.Controls.Add(btnGuncellePdfSec);
            tabIhaleGuncelle.Controls.Add(txtGuncelleDokumanAdi);
            tabIhaleGuncelle.Controls.Add(label21);
            tabIhaleGuncelle.Controls.Add(label20);
            tabIhaleGuncelle.Controls.Add(btnGuncellePdfSil);
            tabIhaleGuncelle.Controls.Add(lstGuncelleDokumanlar);
            tabIhaleGuncelle.Controls.Add(btnIhaleGuncelle);
            tabIhaleGuncelle.Controls.Add(label16);
            tabIhaleGuncelle.Controls.Add(dtpGuncelleBitis);
            tabIhaleGuncelle.Controls.Add(clbGuncelleMKom);
            tabIhaleGuncelle.Controls.Add(label13);
            tabIhaleGuncelle.Controls.Add(cmbGuncelleIhaleSec);
            tabIhaleGuncelle.Controls.Add(clbGuncelleKKom);
            tabIhaleGuncelle.Controls.Add(txtGuncelleIhaleAdi);
            tabIhaleGuncelle.Controls.Add(label15);
            tabIhaleGuncelle.Controls.Add(txtGuncelleIhaleNo);
            tabIhaleGuncelle.Controls.Add(label14);
            tabIhaleGuncelle.Location = new Point(4, 24);
            tabIhaleGuncelle.Name = "tabIhaleGuncelle";
            tabIhaleGuncelle.Size = new Size(1007, 421);
            tabIhaleGuncelle.TabIndex = 2;
            tabIhaleGuncelle.Text = "İhale Güncelleme";
            tabIhaleGuncelle.UseVisualStyleBackColor = true;
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Location = new Point(685, 81);
            label23.Name = "label23";
            label23.Size = new Size(109, 15);
            label23.TabIndex = 20;
            label23.Text = "Kontrol Komisyonu";
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Location = new Point(303, 81);
            label22.Name = "label22";
            label22.Size = new Size(119, 15);
            label22.TabIndex = 19;
            label22.Text = "Muayene Komisyonu";
            // 
            // btnIhaleSil
            // 
            btnIhaleSil.ForeColor = Color.Red;
            btnIhaleSil.Location = new Point(923, 11);
            btnIhaleSil.Name = "btnIhaleSil";
            btnIhaleSil.Size = new Size(75, 23);
            btnIhaleSil.TabIndex = 18;
            btnIhaleSil.Text = "İhaleyi Sil";
            btnIhaleSil.UseVisualStyleBackColor = true;
            btnIhaleSil.Click += btnIhaleSil_Click;
            // 
            // btnGuncellePdfSec
            // 
            btnGuncellePdfSec.Location = new Point(303, 344);
            btnGuncellePdfSec.Name = "btnGuncellePdfSec";
            btnGuncellePdfSec.Size = new Size(200, 23);
            btnGuncellePdfSec.TabIndex = 17;
            btnGuncellePdfSec.Text = "Dosyalardan Döküman Seç";
            btnGuncellePdfSec.UseVisualStyleBackColor = true;
            btnGuncellePdfSec.Click += btnGuncellePdfSec_Click;
            // 
            // txtGuncelleDokumanAdi
            // 
            txtGuncelleDokumanAdi.Location = new Point(303, 315);
            txtGuncelleDokumanAdi.Name = "txtGuncelleDokumanAdi";
            txtGuncelleDokumanAdi.Size = new Size(200, 23);
            txtGuncelleDokumanAdi.TabIndex = 16;
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Location = new Point(303, 300);
            label21.Name = "label21";
            label21.Size = new Size(83, 15);
            label21.TabIndex = 15;
            label21.Text = "Doküman Adı:";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(303, 285);
            label20.Name = "label20";
            label20.Size = new Size(83, 15);
            label20.TabIndex = 14;
            label20.Text = "Doküman Ekle";
            // 
            // btnGuncellePdfSil
            // 
            btnGuncellePdfSil.Location = new Point(11, 385);
            btnGuncellePdfSil.Name = "btnGuncellePdfSil";
            btnGuncellePdfSil.Size = new Size(200, 23);
            btnGuncellePdfSil.TabIndex = 13;
            btnGuncellePdfSil.Text = "Seçili Dokümanı Sil";
            btnGuncellePdfSil.UseVisualStyleBackColor = true;
            btnGuncellePdfSil.Click += btnGuncellePdfSil_Click;
            // 
            // lstGuncelleDokumanlar
            // 
            lstGuncelleDokumanlar.FormattingEnabled = true;
            lstGuncelleDokumanlar.ItemHeight = 15;
            lstGuncelleDokumanlar.Location = new Point(11, 285);
            lstGuncelleDokumanlar.Name = "lstGuncelleDokumanlar";
            lstGuncelleDokumanlar.Size = new Size(200, 94);
            lstGuncelleDokumanlar.TabIndex = 12;
            // 
            // btnIhaleGuncelle
            // 
            btnIhaleGuncelle.Location = new Point(923, 385);
            btnIhaleGuncelle.Name = "btnIhaleGuncelle";
            btnIhaleGuncelle.Size = new Size(75, 23);
            btnIhaleGuncelle.TabIndex = 11;
            btnIhaleGuncelle.Text = "Kaydet";
            btnIhaleGuncelle.UseVisualStyleBackColor = true;
            btnIhaleGuncelle.Click += btnIhaleGuncelle_Click;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(11, 209);
            label16.Name = "label16";
            label16.Size = new Size(92, 15);
            label16.TabIndex = 10;
            label16.Text = "İhale Bitiş Tarihi:";
            // 
            // dtpGuncelleBitis
            // 
            dtpGuncelleBitis.Location = new Point(11, 227);
            dtpGuncelleBitis.Name = "dtpGuncelleBitis";
            dtpGuncelleBitis.Size = new Size(200, 23);
            dtpGuncelleBitis.TabIndex = 9;
            // 
            // clbGuncelleMKom
            // 
            clbGuncelleMKom.FormattingEnabled = true;
            clbGuncelleMKom.Location = new Point(303, 99);
            clbGuncelleMKom.Name = "clbGuncelleMKom";
            clbGuncelleMKom.Size = new Size(300, 148);
            clbGuncelleMKom.TabIndex = 8;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(11, 11);
            label13.Name = "label13";
            label13.Size = new Size(210, 15);
            label13.TabIndex = 1;
            label13.Text = "Güncellemek istediğiniz ihaleyi seçiniz:";
            // 
            // cmbGuncelleIhaleSec
            // 
            cmbGuncelleIhaleSec.FormattingEnabled = true;
            cmbGuncelleIhaleSec.Location = new Point(11, 29);
            cmbGuncelleIhaleSec.Name = "cmbGuncelleIhaleSec";
            cmbGuncelleIhaleSec.Size = new Size(400, 23);
            cmbGuncelleIhaleSec.TabIndex = 0;
            cmbGuncelleIhaleSec.SelectedIndexChanged += cmbGuncelleIhaleSec_SelectedIndexChanged;
            // 
            // clbGuncelleKKom
            // 
            clbGuncelleKKom.FormattingEnabled = true;
            clbGuncelleKKom.Location = new Point(685, 99);
            clbGuncelleKKom.Name = "clbGuncelleKKom";
            clbGuncelleKKom.Size = new Size(300, 148);
            clbGuncelleKKom.TabIndex = 7;
            // 
            // txtGuncelleIhaleAdi
            // 
            txtGuncelleIhaleAdi.Location = new Point(11, 163);
            txtGuncelleIhaleAdi.Name = "txtGuncelleIhaleAdi";
            txtGuncelleIhaleAdi.Size = new Size(200, 23);
            txtGuncelleIhaleAdi.TabIndex = 5;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(11, 145);
            label15.Name = "label15";
            label15.Size = new Size(56, 15);
            label15.TabIndex = 4;
            label15.Text = "İhale Adı:";
            // 
            // txtGuncelleIhaleNo
            // 
            txtGuncelleIhaleNo.Location = new Point(11, 99);
            txtGuncelleIhaleNo.Name = "txtGuncelleIhaleNo";
            txtGuncelleIhaleNo.Size = new Size(200, 23);
            txtGuncelleIhaleNo.TabIndex = 3;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(11, 81);
            label14.Name = "label14";
            label14.Size = new Size(89, 15);
            label14.TabIndex = 2;
            label14.Text = "İhale Numarası:";
            // 
            // tabIhaleEkle
            // 
            tabIhaleEkle.Controls.Add(label19);
            tabIhaleEkle.Controls.Add(btnEklePdfSec);
            tabIhaleEkle.Controls.Add(txtEkleDokumanTuru);
            tabIhaleEkle.Controls.Add(label18);
            tabIhaleEkle.Controls.Add(label17);
            tabIhaleEkle.Controls.Add(txtEkleIhaleNo);
            tabIhaleEkle.Controls.Add(btnIhaleEkleKaydet);
            tabIhaleEkle.Controls.Add(label12);
            tabIhaleEkle.Controls.Add(label11);
            tabIhaleEkle.Controls.Add(clbEkleKKom);
            tabIhaleEkle.Controls.Add(clbEkleMKom);
            tabIhaleEkle.Controls.Add(dtpEkleBitisTarihi);
            tabIhaleEkle.Controls.Add(label10);
            tabIhaleEkle.Controls.Add(label2);
            tabIhaleEkle.Controls.Add(txtEkleIhaleAdi);
            tabIhaleEkle.Controls.Add(label1);
            tabIhaleEkle.Location = new Point(4, 24);
            tabIhaleEkle.Name = "tabIhaleEkle";
            tabIhaleEkle.Size = new Size(1007, 421);
            tabIhaleEkle.TabIndex = 3;
            tabIhaleEkle.Text = "İhale Ekleme";
            tabIhaleEkle.UseVisualStyleBackColor = true;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(226, 305);
            label19.Name = "label19";
            label19.Size = new Size(36, 15);
            label19.TabIndex = 16;
            label19.Text = "(PDF)";
            // 
            // btnEklePdfSec
            // 
            btnEklePdfSec.Location = new Point(20, 301);
            btnEklePdfSec.Name = "btnEklePdfSec";
            btnEklePdfSec.Size = new Size(200, 23);
            btnEklePdfSec.TabIndex = 15;
            btnEklePdfSec.Text = "Dosyalardan Döküman Seç";
            btnEklePdfSec.UseVisualStyleBackColor = true;
            btnEklePdfSec.Click += btnEklePdfSec_Click;
            // 
            // txtEkleDokumanTuru
            // 
            txtEkleDokumanTuru.Location = new Point(20, 272);
            txtEkleDokumanTuru.Name = "txtEkleDokumanTuru";
            txtEkleDokumanTuru.Size = new Size(200, 23);
            txtEkleDokumanTuru.TabIndex = 14;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(20, 254);
            label18.Name = "label18";
            label18.Size = new Size(83, 15);
            label18.TabIndex = 13;
            label18.Text = "Döküman Adı:";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(20, 239);
            label17.Name = "label17";
            label17.Size = new Size(83, 15);
            label17.TabIndex = 12;
            label17.Text = "Döküman Ekle";
            // 
            // txtEkleIhaleNo
            // 
            txtEkleIhaleNo.Location = new Point(20, 35);
            txtEkleIhaleNo.Name = "txtEkleIhaleNo";
            txtEkleIhaleNo.Size = new Size(200, 23);
            txtEkleIhaleNo.TabIndex = 11;
            // 
            // btnIhaleEkleKaydet
            // 
            btnIhaleEkleKaydet.Location = new Point(911, 369);
            btnIhaleEkleKaydet.Name = "btnIhaleEkleKaydet";
            btnIhaleEkleKaydet.Size = new Size(75, 23);
            btnIhaleEkleKaydet.TabIndex = 10;
            btnIhaleEkleKaydet.Text = "Kaydet";
            btnIhaleEkleKaydet.UseVisualStyleBackColor = true;
            btnIhaleEkleKaydet.Click += btnIhaleEkleKaydet_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(686, 17);
            label12.Name = "label12";
            label12.Size = new Size(112, 15);
            label12.TabIndex = 9;
            label12.Text = "Kontrol Komisyonu:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(303, 17);
            label11.Name = "label11";
            label11.Size = new Size(122, 15);
            label11.TabIndex = 8;
            label11.Text = "Muayene Komisyonu:";
            // 
            // clbEkleKKom
            // 
            clbEkleKKom.FormattingEnabled = true;
            clbEkleKKom.Location = new Point(686, 35);
            clbEkleKKom.Name = "clbEkleKKom";
            clbEkleKKom.Size = new Size(300, 292);
            clbEkleKKom.TabIndex = 7;
            // 
            // clbEkleMKom
            // 
            clbEkleMKom.FormattingEnabled = true;
            clbEkleMKom.Location = new Point(303, 35);
            clbEkleMKom.Name = "clbEkleMKom";
            clbEkleMKom.Size = new Size(300, 292);
            clbEkleMKom.TabIndex = 6;
            // 
            // dtpEkleBitisTarihi
            // 
            dtpEkleBitisTarihi.Location = new Point(20, 183);
            dtpEkleBitisTarihi.Name = "dtpEkleBitisTarihi";
            dtpEkleBitisTarihi.Size = new Size(200, 23);
            dtpEkleBitisTarihi.TabIndex = 5;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(20, 165);
            label10.Name = "label10";
            label10.Size = new Size(92, 15);
            label10.TabIndex = 4;
            label10.Text = "İhale Bitiş Tarihi:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 91);
            label2.Name = "label2";
            label2.Size = new Size(56, 15);
            label2.TabIndex = 2;
            label2.Text = "İhale Adı:";
            // 
            // txtEkleIhaleAdi
            // 
            txtEkleIhaleAdi.Location = new Point(20, 109);
            txtEkleIhaleAdi.Name = "txtEkleIhaleAdi";
            txtEkleIhaleAdi.Size = new Size(200, 23);
            txtEkleIhaleAdi.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 17);
            label1.Name = "label1";
            label1.Size = new Size(89, 15);
            label1.TabIndex = 0;
            label1.Text = "İhale Numarası:";
            // 
            // tabKullaniciEkle
            // 
            tabKullaniciEkle.Controls.Add(cmbEkleYetki);
            tabKullaniciEkle.Controls.Add(label33);
            tabKullaniciEkle.Controls.Add(txtEkleSifre);
            tabKullaniciEkle.Controls.Add(label34);
            tabKullaniciEkle.Controls.Add(txtEkleKullaniciAdi);
            tabKullaniciEkle.Controls.Add(label32);
            tabKullaniciEkle.Controls.Add(txtEkleEmail);
            tabKullaniciEkle.Controls.Add(btnEkleKullanici);
            tabKullaniciEkle.Controls.Add(label24);
            tabKullaniciEkle.Controls.Add(label26);
            tabKullaniciEkle.Controls.Add(txtEkleSoyad);
            tabKullaniciEkle.Controls.Add(label25);
            tabKullaniciEkle.Controls.Add(txtEkleUnvan);
            tabKullaniciEkle.Controls.Add(label30);
            tabKullaniciEkle.Controls.Add(txtEkleTel);
            tabKullaniciEkle.Controls.Add(label29);
            tabKullaniciEkle.Controls.Add(txtEkleAd);
            tabKullaniciEkle.Controls.Add(label28);
            tabKullaniciEkle.Controls.Add(txtEkleTc);
            tabKullaniciEkle.Controls.Add(label27);
            tabKullaniciEkle.Location = new Point(4, 24);
            tabKullaniciEkle.Name = "tabKullaniciEkle";
            tabKullaniciEkle.Size = new Size(1007, 421);
            tabKullaniciEkle.TabIndex = 4;
            tabKullaniciEkle.Text = "Kullanıcı Ekleme";
            tabKullaniciEkle.UseVisualStyleBackColor = true;
            // 
            // cmbEkleYetki
            // 
            cmbEkleYetki.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEkleYetki.FormattingEnabled = true;
            cmbEkleYetki.Items.AddRange(new object[] { "Admin", "Normal" });
            cmbEkleYetki.Location = new Point(116, 236);
            cmbEkleYetki.Name = "cmbEkleYetki";
            cmbEkleYetki.Size = new Size(300, 23);
            cmbEkleYetki.TabIndex = 39;
            // 
            // label33
            // 
            label33.AutoSize = true;
            label33.Location = new Point(571, 65);
            label33.Name = "label33";
            label33.Size = new Size(76, 15);
            label33.TabIndex = 35;
            label33.Text = "Kullanıcı Adı:";
            // 
            // txtEkleSifre
            // 
            txtEkleSifre.Location = new Point(653, 91);
            txtEkleSifre.Name = "txtEkleSifre";
            txtEkleSifre.Size = new Size(300, 23);
            txtEkleSifre.TabIndex = 38;
            // 
            // label34
            // 
            label34.AutoSize = true;
            label34.Location = new Point(614, 94);
            label34.Name = "label34";
            label34.Size = new Size(33, 15);
            label34.TabIndex = 36;
            label34.Text = "Şifre:";
            // 
            // txtEkleKullaniciAdi
            // 
            txtEkleKullaniciAdi.Location = new Point(653, 62);
            txtEkleKullaniciAdi.Name = "txtEkleKullaniciAdi";
            txtEkleKullaniciAdi.Size = new Size(300, 23);
            txtEkleKullaniciAdi.TabIndex = 37;
            // 
            // label32
            // 
            label32.AutoSize = true;
            label32.Location = new Point(25, 18);
            label32.Name = "label32";
            label32.Size = new Size(103, 15);
            label32.TabIndex = 34;
            label32.Text = "Yeni kullanıcı ekle:";
            // 
            // txtEkleEmail
            // 
            txtEkleEmail.Location = new Point(116, 149);
            txtEkleEmail.Name = "txtEkleEmail";
            txtEkleEmail.Size = new Size(300, 23);
            txtEkleEmail.TabIndex = 29;
            // 
            // btnEkleKullanici
            // 
            btnEkleKullanici.Location = new Point(853, 282);
            btnEkleKullanici.Name = "btnEkleKullanici";
            btnEkleKullanici.Size = new Size(100, 23);
            btnEkleKullanici.TabIndex = 2;
            btnEkleKullanici.Text = "Kullanıcı Ekle";
            btnEkleKullanici.UseVisualStyleBackColor = true;
            btnEkleKullanici.Click += btnEkleKullanici_Click;
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Location = new Point(30, 152);
            label24.Name = "label24";
            label24.Size = new Size(80, 15);
            label24.TabIndex = 22;
            label24.Text = "E-Mail Adresi:";
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Location = new Point(82, 62);
            label26.Name = "label26";
            label26.Size = new Size(28, 15);
            label26.TabIndex = 19;
            label26.Text = "Adı:";
            // 
            // txtEkleSoyad
            // 
            txtEkleSoyad.Location = new Point(116, 88);
            txtEkleSoyad.Name = "txtEkleSoyad";
            txtEkleSoyad.Size = new Size(300, 23);
            txtEkleSoyad.TabIndex = 27;
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Location = new Point(60, 181);
            label25.Name = "label25";
            label25.Size = new Size(50, 15);
            label25.TabIndex = 23;
            label25.Text = "Cep No:";
            // 
            // txtEkleUnvan
            // 
            txtEkleUnvan.Location = new Point(116, 207);
            txtEkleUnvan.Name = "txtEkleUnvan";
            txtEkleUnvan.Size = new Size(300, 23);
            txtEkleUnvan.TabIndex = 31;
            // 
            // label30
            // 
            label30.AutoSize = true;
            label30.Location = new Point(65, 91);
            label30.Name = "label30";
            label30.Size = new Size(45, 15);
            label30.TabIndex = 20;
            label30.Text = "Soyadı:";
            // 
            // txtEkleTel
            // 
            txtEkleTel.Location = new Point(116, 178);
            txtEkleTel.Name = "txtEkleTel";
            txtEkleTel.Size = new Size(300, 23);
            txtEkleTel.TabIndex = 30;
            // 
            // label29
            // 
            label29.AutoSize = true;
            label29.Location = new Point(63, 210);
            label29.Name = "label29";
            label29.Size = new Size(47, 15);
            label29.TabIndex = 24;
            label29.Text = "Ünvanı:";
            // 
            // txtEkleAd
            // 
            txtEkleAd.Location = new Point(116, 59);
            txtEkleAd.Name = "txtEkleAd";
            txtEkleAd.Size = new Size(300, 23);
            txtEkleAd.TabIndex = 26;
            // 
            // label28
            // 
            label28.AutoSize = true;
            label28.Location = new Point(75, 239);
            label28.Name = "label28";
            label28.Size = new Size(35, 15);
            label28.TabIndex = 25;
            label28.Text = "Yetki:";
            // 
            // txtEkleTc
            // 
            txtEkleTc.Location = new Point(116, 120);
            txtEkleTc.Name = "txtEkleTc";
            txtEkleTc.Size = new Size(300, 23);
            txtEkleTc.TabIndex = 28;
            // 
            // label27
            // 
            label27.AutoSize = true;
            label27.Location = new Point(60, 123);
            label27.Name = "label27";
            label27.Size = new Size(50, 15);
            label27.TabIndex = 21;
            label27.Text = "T.C. No:";
            // 
            // AnaEkran
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1014, 450);
            Controls.Add(tabControl1);
            Name = "AnaEkran";
            Text = "İhale Takip Ve Arşiv Otomasyonu";
            Load += AnaEkran_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            tabControl1.ResumeLayout(false);
            tabIhaleBilgi.ResumeLayout(false);
            tabIhaleBilgi.PerformLayout();
            tabKullaniciBilgi.ResumeLayout(false);
            tabKullaniciBilgi.PerformLayout();
            tabIhaleGuncelle.ResumeLayout(false);
            tabIhaleGuncelle.PerformLayout();
            tabIhaleEkle.ResumeLayout(false);
            tabIhaleEkle.PerformLayout();
            tabKullaniciEkle.ResumeLayout(false);
            tabKullaniciEkle.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private TextBox txtAd;
        private TextBox txtSoyad;
        private TextBox txtTC;
        private TextBox txtEmail;
        private TextBox txtTel;
        private TextBox txtUnvan;
        private TextBox txtYetki;
        private Button button1;
        private System.Windows.Forms.Timer timer1;
        private TabControl tabControl1;
        private TabPage tabIhaleBilgi;
        private TabPage tabKullaniciBilgi;
        private TabPage tabIhaleGuncelle;
        private TabPage tabIhaleEkle;
        private DataGridViewTextBoxColumn colIhaleNo;
        private DataGridViewTextBoxColumn colIhaleAdı;
        private DataGridViewTextBoxColumn colMuayeneKomisyonu;
        private DataGridViewTextBoxColumn colKontrolKomisyonu;
        private DataGridViewTextBoxColumn colIsinBitisi;
        private DataGridViewTextBoxColumn colDokuman;
        private CheckBox chkDevamEdenler;
        private MonthCalendar monthCalendar1;
        private Label label10;
        private TextBox txtGuncelleIhaleAdi;
        private Label label2;
        private TextBox txtEkleIhaleAdi;
        private Label label1;
        private DateTimePicker dtpEkleBitisTarihi;
        private Label label12;
        private Label label11;
        private CheckedListBox clbEkleKKom;
        private CheckedListBox clbEkleMKom;
        private Button btnIhaleEkleKaydet;
        private TextBox txtEkleIhaleNo;
        private Label label13;
        private ComboBox cmbGuncelleIhaleSec;
        private CheckedListBox clbGuncelleKKom;
        private Label label15;
        private TextBox txtGuncelleIhaleNo;
        private Label label14;
        private CheckedListBox clbGuncelleMKom;
        private Label label16;
        private DateTimePicker dtpGuncelleBitis;
        private Button btnIhaleGuncelle;
        private ListBox lstGuncelleDokumanlar;
        private Label label19;
        private Button btnEklePdfSec;
        private TextBox txtEkleDokumanTuru;
        private Label label18;
        private Label label17;
        private TextBox txtGuncelleDokumanAdi;
        private Label label21;
        private Label label20;
        private Button btnGuncellePdfSil;
        private Button btnGuncellePdfSec;
        private Button btnIhaleSil;
        private Label label22;
        private Label label23;
        private TabPage tabKullaniciEkle;
        private Button btnEkleKullanici;
        private Label label31;
        private Label label32;
        private TextBox txtEkleEmail;
        private Label label24;
        private Label label26;
        private TextBox txtEkleSoyad;
        private Label label25;
        private TextBox txtEkleUnvan;
        private Label label30;
        private TextBox txtEkleTel;
        private Label label29;
        private TextBox txtEkleAd;
        private Label label28;
        private TextBox txtEkleTc;
        private Label label27;
        private ComboBox cmbEkleYetki;
        private Label label33;
        private TextBox txtEkleSifre;
        private Label label34;
        private TextBox txtEkleKullaniciAdi;
    }
}