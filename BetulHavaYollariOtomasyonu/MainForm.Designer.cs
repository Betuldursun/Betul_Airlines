namespace BetulHavaYollariOtomasyonu
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelUst = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.tabAna = new System.Windows.Forms.TabControl();
            this.tpUcuslar = new System.Windows.Forms.TabPage();
            this.dgvUcus = new System.Windows.Forms.DataGridView();
            this.grpUcus = new System.Windows.Forms.GroupBox();
            this.txtUcusKodu = new System.Windows.Forms.TextBox();
            this.lblUcusKodu = new System.Windows.Forms.Label();
            this.cmbUcusKalkis = new System.Windows.Forms.ComboBox();
            this.lblUcusKalkis = new System.Windows.Forms.Label();
            this.cmbUcusVaris = new System.Windows.Forms.ComboBox();
            this.lblUcusVaris = new System.Windows.Forms.Label();
            this.dtpUcusKalkis = new System.Windows.Forms.DateTimePicker();
            this.lblUcusKalkisZaman = new System.Windows.Forms.Label();
            this.dtpUcusVaris = new System.Windows.Forms.DateTimePicker();
            this.lblUcusVarisZaman = new System.Windows.Forms.Label();
            this.numUcusFiyat = new System.Windows.Forms.NumericUpDown();
            this.lblUcusFiyat = new System.Windows.Forms.Label();
            this.numUcusKoltuk = new System.Windows.Forms.NumericUpDown();
            this.lblUcusKoltuk = new System.Windows.Forms.Label();
            this.btnUcusEkle = new System.Windows.Forms.Button();
            this.btnUcusGuncelle = new System.Windows.Forms.Button();
            this.btnUcusSil = new System.Windows.Forms.Button();
            this.btnUcusTemizle = new System.Windows.Forms.Button();
            this.lblUcusNot = new System.Windows.Forms.Label();
            this.tpHavalimanlari = new System.Windows.Forms.TabPage();
            this.dgvHavalimani = new System.Windows.Forms.DataGridView();
            this.grpHavalimani = new System.Windows.Forms.GroupBox();
            this.txtHavKod = new System.Windows.Forms.TextBox();
            this.lblHavKod = new System.Windows.Forms.Label();
            this.txtHavAd = new System.Windows.Forms.TextBox();
            this.lblHavAd = new System.Windows.Forms.Label();
            this.txtHavSehir = new System.Windows.Forms.TextBox();
            this.lblHavSehir = new System.Windows.Forms.Label();
            this.btnHavEkle = new System.Windows.Forms.Button();
            this.btnHavGuncelle = new System.Windows.Forms.Button();
            this.btnHavSil = new System.Windows.Forms.Button();
            this.btnHavTemizle = new System.Windows.Forms.Button();
            this.lblHavNot = new System.Windows.Forms.Label();
            this.tpYolcular = new System.Windows.Forms.TabPage();
            this.dgvYolcu = new System.Windows.Forms.DataGridView();
            this.grpYolcu = new System.Windows.Forms.GroupBox();
            this.txtYolcuTc = new System.Windows.Forms.TextBox();
            this.lblYolcuTc = new System.Windows.Forms.Label();
            this.txtYolcuAd = new System.Windows.Forms.TextBox();
            this.lblYolcuAd = new System.Windows.Forms.Label();
            this.txtYolcuSoyad = new System.Windows.Forms.TextBox();
            this.lblYolcuSoyad = new System.Windows.Forms.Label();
            this.dtpYolcuDogum = new System.Windows.Forms.DateTimePicker();
            this.lblYolcuDogum = new System.Windows.Forms.Label();
            this.cmbYolcuCinsiyet = new System.Windows.Forms.ComboBox();
            this.lblYolcuCinsiyet = new System.Windows.Forms.Label();
            this.txtYolcuTelefon = new System.Windows.Forms.TextBox();
            this.lblYolcuTelefon = new System.Windows.Forms.Label();
            this.txtYolcuEmail = new System.Windows.Forms.TextBox();
            this.lblYolcuEmail = new System.Windows.Forms.Label();
            this.btnYolcuEkle = new System.Windows.Forms.Button();
            this.btnYolcuGuncelle = new System.Windows.Forms.Button();
            this.btnYolcuSil = new System.Windows.Forms.Button();
            this.btnYolcuTemizle = new System.Windows.Forms.Button();
            this.lblYolcuNot = new System.Windows.Forms.Label();
            this.tpRezervasyonlar = new System.Windows.Forms.TabPage();
            this.dgvRezervasyon = new System.Windows.Forms.DataGridView();
            this.grpRezervasyon = new System.Windows.Forms.GroupBox();
            this.txtRezervasyonPnr = new System.Windows.Forms.TextBox();
            this.lblRezPnr = new System.Windows.Forms.Label();
            this.cmbRezervasyonYolcu = new System.Windows.Forms.ComboBox();
            this.lblRezYolcu = new System.Windows.Forms.Label();
            this.cmbRezervasyonUcus = new System.Windows.Forms.ComboBox();
            this.lblRezUcus = new System.Windows.Forms.Label();
            this.cmbRezervasyonDurum = new System.Windows.Forms.ComboBox();
            this.lblRezDurum = new System.Windows.Forms.Label();
            this.btnRezEkle = new System.Windows.Forms.Button();
            this.btnRezGuncelle = new System.Windows.Forms.Button();
            this.btnRezSil = new System.Windows.Forms.Button();
            this.btnRezTemizle = new System.Windows.Forms.Button();
            this.lblRezNot = new System.Windows.Forms.Label();
            this.tpBiletler = new System.Windows.Forms.TabPage();
            this.dgvBilet = new System.Windows.Forms.DataGridView();
            this.grpBilet = new System.Windows.Forms.GroupBox();
            this.cmbBiletRezervasyon = new System.Windows.Forms.ComboBox();
            this.lblBiletRez = new System.Windows.Forms.Label();
            this.txtBiletKoltuk = new System.Windows.Forms.TextBox();
            this.lblBiletKoltuk = new System.Windows.Forms.Label();
            this.cmbBiletSinif = new System.Windows.Forms.ComboBox();
            this.lblBiletSinif = new System.Windows.Forms.Label();
            this.numBiletFiyat = new System.Windows.Forms.NumericUpDown();
            this.lblBiletFiyat = new System.Windows.Forms.Label();
            this.btnBiletEkle = new System.Windows.Forms.Button();
            this.btnBiletGuncelle = new System.Windows.Forms.Button();
            this.btnBiletSil = new System.Windows.Forms.Button();
            this.btnBiletTemizle = new System.Windows.Forms.Button();
            this.lblBiletNot = new System.Windows.Forms.Label();
            this.tpOdemeler = new System.Windows.Forms.TabPage();
            this.dgvOdeme = new System.Windows.Forms.DataGridView();
            this.grpOdeme = new System.Windows.Forms.GroupBox();
            this.cmbOdemeBilet = new System.Windows.Forms.ComboBox();
            this.lblOdemeBilet = new System.Windows.Forms.Label();
            this.numOdemeTutar = new System.Windows.Forms.NumericUpDown();
            this.lblOdemeTutar = new System.Windows.Forms.Label();
            this.cmbOdemeTuru = new System.Windows.Forms.ComboBox();
            this.lblOdemeTur = new System.Windows.Forms.Label();
            this.btnOdemeEkle = new System.Windows.Forms.Button();
            this.btnOdemeGuncelle = new System.Windows.Forms.Button();
            this.btnOdemeSil = new System.Windows.Forms.Button();
            this.btnOdemeTemizle = new System.Windows.Forms.Button();
            this.lblOdemeNot = new System.Windows.Forms.Label();
            this.tpBagajlar = new System.Windows.Forms.TabPage();
            this.dgvBagaj = new System.Windows.Forms.DataGridView();
            this.grpBagaj = new System.Windows.Forms.GroupBox();
            this.cmbBagajBilet = new System.Windows.Forms.ComboBox();
            this.lblBagajBilet = new System.Windows.Forms.Label();
            this.numBagajAgirlik = new System.Windows.Forms.NumericUpDown();
            this.lblBagajAgirlik = new System.Windows.Forms.Label();
            this.cmbBagajTuru = new System.Windows.Forms.ComboBox();
            this.lblBagajTur = new System.Windows.Forms.Label();
            this.numBagajUcret = new System.Windows.Forms.NumericUpDown();
            this.lblBagajUcret = new System.Windows.Forms.Label();
            this.btnBagajEkle = new System.Windows.Forms.Button();
            this.btnBagajGuncelle = new System.Windows.Forms.Button();
            this.btnBagajSil = new System.Windows.Forms.Button();
            this.btnBagajTemizle = new System.Windows.Forms.Button();
            this.lblBagajNot = new System.Windows.Forms.Label();
            this.tpRaporlar = new System.Windows.Forms.TabPage();
            this.dgvRapor = new System.Windows.Forms.DataGridView();
            this.btnRaporEnPahali = new System.Windows.Forms.Button();
            this.btnRaporYolcuOzet = new System.Windows.Forms.Button();
            this.btnRaporDoluluk = new System.Windows.Forms.Button();
            this.panelUst.SuspendLayout();
            this.tabAna.SuspendLayout();
            this.tpUcuslar.SuspendLayout();
            this.grpUcus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUcus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUcusFiyat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUcusKoltuk)).BeginInit();
            this.tpHavalimanlari.SuspendLayout();
            this.grpHavalimani.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHavalimani)).BeginInit();
            this.tpYolcular.SuspendLayout();
            this.grpYolcu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvYolcu)).BeginInit();
            this.tpRezervasyonlar.SuspendLayout();
            this.grpRezervasyon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRezervasyon)).BeginInit();
            this.tpBiletler.SuspendLayout();
            this.grpBilet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBilet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBiletFiyat)).BeginInit();
            this.tpOdemeler.SuspendLayout();
            this.grpOdeme.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOdeme)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numOdemeTutar)).BeginInit();
            this.tpBagajlar.SuspendLayout();
            this.grpBagaj.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBagaj)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBagajAgirlik)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBagajUcret)).BeginInit();
            this.tpRaporlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRapor)).BeginInit();
            this.SuspendLayout();
            //
            // panelUst
            //
            this.panelUst.BackColor = System.Drawing.Color.FromArgb(20, 48, 96);
            this.panelUst.Controls.Add(this.lblAltBaslik);
            this.panelUst.Controls.Add(this.lblBaslik);
            this.panelUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelUst.Location = new System.Drawing.Point(0, 0);
            this.panelUst.Name = "panelUst";
            this.panelUst.Size = new System.Drawing.Size(1280, 66);
            this.panelUst.TabIndex = 0;
            //
            // lblBaslik
            //
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(20, 9);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Text = "Betül Hava Yolları Otomasyonu";
            //
            // lblAltBaslik
            //
            this.lblAltBaslik.AutoSize = true;
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(190, 210, 240);
            this.lblAltBaslik.Location = new System.Drawing.Point(23, 42);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Text = "Uçuş, Rezervasyon, Bilet ve Ödeme Yönetim Sistemi";
            //
            // tabAna
            //
            this.tabAna.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.tabAna.Controls.Add(this.tpUcuslar);
            this.tabAna.Controls.Add(this.tpHavalimanlari);
            this.tabAna.Controls.Add(this.tpYolcular);
            this.tabAna.Controls.Add(this.tpRezervasyonlar);
            this.tabAna.Controls.Add(this.tpBiletler);
            this.tabAna.Controls.Add(this.tpOdemeler);
            this.tabAna.Controls.Add(this.tpBagajlar);
            this.tabAna.Controls.Add(this.tpRaporlar);
            this.tabAna.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.tabAna.Location = new System.Drawing.Point(12, 76);
            this.tabAna.Name = "tabAna";
            this.tabAna.SelectedIndex = 0;
            this.tabAna.Size = new System.Drawing.Size(1256, 672);
            this.tabAna.TabIndex = 1;
            //
            // tpUcuslar
            //
            this.tpUcuslar.Controls.Add(this.dgvUcus);
            this.tpUcuslar.Controls.Add(this.grpUcus);
            this.tpUcuslar.Location = new System.Drawing.Point(4, 31);
            this.tpUcuslar.Name = "tpUcuslar";
            this.tpUcuslar.Size = new System.Drawing.Size(1248, 637);
            this.tpUcuslar.TabIndex = 0;
            this.tpUcuslar.Text = "Uçuşlar";
            this.tpUcuslar.UseVisualStyleBackColor = true;
            //
            // dgvUcus
            //
            this.dgvUcus.AllowUserToAddRows = false;
            this.dgvUcus.AllowUserToDeleteRows = false;
            this.dgvUcus.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvUcus.BackgroundColor = System.Drawing.Color.White;
            this.dgvUcus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvUcus.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvUcus.Location = new System.Drawing.Point(12, 14);
            this.dgvUcus.MultiSelect = false;
            this.dgvUcus.Name = "dgvUcus";
            this.dgvUcus.ReadOnly = true;
            this.dgvUcus.RowHeadersVisible = false;
            this.dgvUcus.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUcus.Size = new System.Drawing.Size(822, 604);
            this.dgvUcus.TabIndex = 0;
            this.dgvUcus.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUcus_CellClick);
            //
            // grpUcus
            //
            this.grpUcus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpUcus.Controls.Add(this.lblUcusNot);
            this.grpUcus.Controls.Add(this.btnUcusTemizle);
            this.grpUcus.Controls.Add(this.btnUcusSil);
            this.grpUcus.Controls.Add(this.btnUcusGuncelle);
            this.grpUcus.Controls.Add(this.btnUcusEkle);
            this.grpUcus.Controls.Add(this.numUcusKoltuk);
            this.grpUcus.Controls.Add(this.lblUcusKoltuk);
            this.grpUcus.Controls.Add(this.numUcusFiyat);
            this.grpUcus.Controls.Add(this.lblUcusFiyat);
            this.grpUcus.Controls.Add(this.dtpUcusVaris);
            this.grpUcus.Controls.Add(this.lblUcusVarisZaman);
            this.grpUcus.Controls.Add(this.dtpUcusKalkis);
            this.grpUcus.Controls.Add(this.lblUcusKalkisZaman);
            this.grpUcus.Controls.Add(this.cmbUcusVaris);
            this.grpUcus.Controls.Add(this.lblUcusVaris);
            this.grpUcus.Controls.Add(this.cmbUcusKalkis);
            this.grpUcus.Controls.Add(this.lblUcusKalkis);
            this.grpUcus.Controls.Add(this.txtUcusKodu);
            this.grpUcus.Controls.Add(this.lblUcusKodu);
            this.grpUcus.Location = new System.Drawing.Point(846, 14);
            this.grpUcus.Name = "grpUcus";
            this.grpUcus.Size = new System.Drawing.Size(394, 604);
            this.grpUcus.TabIndex = 1;
            this.grpUcus.TabStop = false;
            this.grpUcus.Text = "Uçuş Bilgileri";
            //
            // txtUcusKodu
            //
            this.txtUcusKodu.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtUcusKodu.MaxLength = 8;
            this.txtUcusKodu.Location = new System.Drawing.Point(150, 36);
            this.txtUcusKodu.Name = "txtUcusKodu";
            this.txtUcusKodu.Size = new System.Drawing.Size(226, 27);
            this.txtUcusKodu.TabIndex = 0;
            //
            // lblUcusKodu
            //
            this.lblUcusKodu.AutoSize = true;
            this.lblUcusKodu.Location = new System.Drawing.Point(16, 41);
            this.lblUcusKodu.Name = "lblUcusKodu";
            this.lblUcusKodu.Text = "Uçuş Kodu:";
            //
            // cmbUcusKalkis
            //
            this.cmbUcusKalkis.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUcusKalkis.FormattingEnabled = true;
            this.cmbUcusKalkis.Location = new System.Drawing.Point(150, 80);
            this.cmbUcusKalkis.Name = "cmbUcusKalkis";
            this.cmbUcusKalkis.Size = new System.Drawing.Size(226, 28);
            this.cmbUcusKalkis.TabIndex = 1;
            //
            // lblUcusKalkis
            //
            this.lblUcusKalkis.AutoSize = true;
            this.lblUcusKalkis.Location = new System.Drawing.Point(16, 85);
            this.lblUcusKalkis.Name = "lblUcusKalkis";
            this.lblUcusKalkis.Text = "Kalkış Havalimanı:";
            //
            // cmbUcusVaris
            //
            this.cmbUcusVaris.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUcusVaris.FormattingEnabled = true;
            this.cmbUcusVaris.Location = new System.Drawing.Point(150, 124);
            this.cmbUcusVaris.Name = "cmbUcusVaris";
            this.cmbUcusVaris.Size = new System.Drawing.Size(226, 28);
            this.cmbUcusVaris.TabIndex = 2;
            //
            // lblUcusVaris
            //
            this.lblUcusVaris.AutoSize = true;
            this.lblUcusVaris.Location = new System.Drawing.Point(16, 129);
            this.lblUcusVaris.Name = "lblUcusVaris";
            this.lblUcusVaris.Text = "Varış Havalimanı:";
            //
            // dtpUcusKalkis
            //
            this.dtpUcusKalkis.CustomFormat = "dd.MM.yyyy HH:mm";
            this.dtpUcusKalkis.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpUcusKalkis.Location = new System.Drawing.Point(150, 168);
            this.dtpUcusKalkis.Name = "dtpUcusKalkis";
            this.dtpUcusKalkis.Size = new System.Drawing.Size(226, 28);
            this.dtpUcusKalkis.TabIndex = 3;
            //
            // lblUcusKalkisZaman
            //
            this.lblUcusKalkisZaman.AutoSize = true;
            this.lblUcusKalkisZaman.Location = new System.Drawing.Point(16, 173);
            this.lblUcusKalkisZaman.Name = "lblUcusKalkisZaman";
            this.lblUcusKalkisZaman.Text = "Kalkış Zamanı:";
            //
            // dtpUcusVaris
            //
            this.dtpUcusVaris.CustomFormat = "dd.MM.yyyy HH:mm";
            this.dtpUcusVaris.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpUcusVaris.Location = new System.Drawing.Point(150, 212);
            this.dtpUcusVaris.Name = "dtpUcusVaris";
            this.dtpUcusVaris.Size = new System.Drawing.Size(226, 28);
            this.dtpUcusVaris.TabIndex = 4;
            //
            // lblUcusVarisZaman
            //
            this.lblUcusVarisZaman.AutoSize = true;
            this.lblUcusVarisZaman.Location = new System.Drawing.Point(16, 217);
            this.lblUcusVarisZaman.Name = "lblUcusVarisZaman";
            this.lblUcusVarisZaman.Text = "Varış Zamanı:";
            //
            // numUcusFiyat
            //
            this.numUcusFiyat.DecimalPlaces = 2;
            this.numUcusFiyat.Maximum = 1000000;
            this.numUcusFiyat.Location = new System.Drawing.Point(150, 256);
            this.numUcusFiyat.Name = "numUcusFiyat";
            this.numUcusFiyat.Size = new System.Drawing.Size(226, 27);
            this.numUcusFiyat.TabIndex = 5;
            //
            // lblUcusFiyat
            //
            this.lblUcusFiyat.AutoSize = true;
            this.lblUcusFiyat.Location = new System.Drawing.Point(16, 261);
            this.lblUcusFiyat.Name = "lblUcusFiyat";
            this.lblUcusFiyat.Text = "Temel Fiyat (TL):";
            //
            // numUcusKoltuk
            //
            this.numUcusKoltuk.Maximum = 1000;
            this.numUcusKoltuk.Minimum = 1;
            this.numUcusKoltuk.Value = 180;
            this.numUcusKoltuk.Location = new System.Drawing.Point(150, 300);
            this.numUcusKoltuk.Name = "numUcusKoltuk";
            this.numUcusKoltuk.Size = new System.Drawing.Size(226, 27);
            this.numUcusKoltuk.TabIndex = 6;
            //
            // lblUcusKoltuk
            //
            this.lblUcusKoltuk.AutoSize = true;
            this.lblUcusKoltuk.Location = new System.Drawing.Point(16, 305);
            this.lblUcusKoltuk.Name = "lblUcusKoltuk";
            this.lblUcusKoltuk.Text = "Toplam Koltuk:";
            //
            // btnUcusEkle
            //
            this.btnUcusEkle.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.btnUcusEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUcusEkle.FlatAppearance.BorderSize = 0;
            this.btnUcusEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUcusEkle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnUcusEkle.ForeColor = System.Drawing.Color.White;
            this.btnUcusEkle.Location = new System.Drawing.Point(16, 360);
            this.btnUcusEkle.Name = "btnUcusEkle";
            this.btnUcusEkle.Size = new System.Drawing.Size(174, 40);
            this.btnUcusEkle.TabIndex = 7;
            this.btnUcusEkle.Text = "Ekle";
            this.btnUcusEkle.UseVisualStyleBackColor = false;
            this.btnUcusEkle.Click += new System.EventHandler(this.btnUcusEkle_Click);
            //
            // btnUcusGuncelle
            //
            this.btnUcusGuncelle.BackColor = System.Drawing.Color.FromArgb(41, 128, 185);
            this.btnUcusGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUcusGuncelle.FlatAppearance.BorderSize = 0;
            this.btnUcusGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUcusGuncelle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnUcusGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnUcusGuncelle.Location = new System.Drawing.Point(204, 360);
            this.btnUcusGuncelle.Name = "btnUcusGuncelle";
            this.btnUcusGuncelle.Size = new System.Drawing.Size(174, 40);
            this.btnUcusGuncelle.TabIndex = 8;
            this.btnUcusGuncelle.Text = "Güncelle";
            this.btnUcusGuncelle.UseVisualStyleBackColor = false;
            this.btnUcusGuncelle.Click += new System.EventHandler(this.btnUcusGuncelle_Click);
            //
            // btnUcusSil
            //
            this.btnUcusSil.BackColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.btnUcusSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUcusSil.FlatAppearance.BorderSize = 0;
            this.btnUcusSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUcusSil.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnUcusSil.ForeColor = System.Drawing.Color.White;
            this.btnUcusSil.Location = new System.Drawing.Point(16, 412);
            this.btnUcusSil.Name = "btnUcusSil";
            this.btnUcusSil.Size = new System.Drawing.Size(174, 40);
            this.btnUcusSil.TabIndex = 9;
            this.btnUcusSil.Text = "Sil";
            this.btnUcusSil.UseVisualStyleBackColor = false;
            this.btnUcusSil.Click += new System.EventHandler(this.btnUcusSil_Click);
            //
            // btnUcusTemizle
            //
            this.btnUcusTemizle.BackColor = System.Drawing.Color.FromArgb(127, 140, 141);
            this.btnUcusTemizle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUcusTemizle.FlatAppearance.BorderSize = 0;
            this.btnUcusTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUcusTemizle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnUcusTemizle.ForeColor = System.Drawing.Color.White;
            this.btnUcusTemizle.Location = new System.Drawing.Point(204, 412);
            this.btnUcusTemizle.Name = "btnUcusTemizle";
            this.btnUcusTemizle.Size = new System.Drawing.Size(174, 40);
            this.btnUcusTemizle.TabIndex = 10;
            this.btnUcusTemizle.Text = "Temizle";
            this.btnUcusTemizle.UseVisualStyleBackColor = false;
            this.btnUcusTemizle.Click += new System.EventHandler(this.btnUcusTemizle_Click);
            //
            // lblUcusNot
            //
            this.lblUcusNot.AutoSize = true;
            this.lblUcusNot.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Italic);
            this.lblUcusNot.ForeColor = System.Drawing.Color.DimGray;
            this.lblUcusNot.Location = new System.Drawing.Point(16, 478);
            this.lblUcusNot.Name = "lblUcusNot";
            this.lblUcusNot.Text = "Güncelleme veya silme için listeden bir kayıt seçin.";
            //
            // tpHavalimanlari
            //
            this.tpHavalimanlari.Controls.Add(this.dgvHavalimani);
            this.tpHavalimanlari.Controls.Add(this.grpHavalimani);
            this.tpHavalimanlari.Location = new System.Drawing.Point(4, 31);
            this.tpHavalimanlari.Name = "tpHavalimanlari";
            this.tpHavalimanlari.Size = new System.Drawing.Size(1248, 637);
            this.tpHavalimanlari.TabIndex = 1;
            this.tpHavalimanlari.Text = "Havalimanları";
            this.tpHavalimanlari.UseVisualStyleBackColor = true;
            //
            // dgvHavalimani
            //
            this.dgvHavalimani.AllowUserToAddRows = false;
            this.dgvHavalimani.AllowUserToDeleteRows = false;
            this.dgvHavalimani.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvHavalimani.BackgroundColor = System.Drawing.Color.White;
            this.dgvHavalimani.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvHavalimani.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvHavalimani.Location = new System.Drawing.Point(12, 14);
            this.dgvHavalimani.MultiSelect = false;
            this.dgvHavalimani.Name = "dgvHavalimani";
            this.dgvHavalimani.ReadOnly = true;
            this.dgvHavalimani.RowHeadersVisible = false;
            this.dgvHavalimani.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHavalimani.Size = new System.Drawing.Size(822, 604);
            this.dgvHavalimani.TabIndex = 0;
            this.dgvHavalimani.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHavalimani_CellClick);
            //
            // grpHavalimani
            //
            this.grpHavalimani.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpHavalimani.Controls.Add(this.lblHavNot);
            this.grpHavalimani.Controls.Add(this.btnHavTemizle);
            this.grpHavalimani.Controls.Add(this.btnHavSil);
            this.grpHavalimani.Controls.Add(this.btnHavGuncelle);
            this.grpHavalimani.Controls.Add(this.btnHavEkle);
            this.grpHavalimani.Controls.Add(this.txtHavSehir);
            this.grpHavalimani.Controls.Add(this.lblHavSehir);
            this.grpHavalimani.Controls.Add(this.txtHavAd);
            this.grpHavalimani.Controls.Add(this.lblHavAd);
            this.grpHavalimani.Controls.Add(this.txtHavKod);
            this.grpHavalimani.Controls.Add(this.lblHavKod);
            this.grpHavalimani.Location = new System.Drawing.Point(846, 14);
            this.grpHavalimani.Name = "grpHavalimani";
            this.grpHavalimani.Size = new System.Drawing.Size(394, 604);
            this.grpHavalimani.TabIndex = 1;
            this.grpHavalimani.TabStop = false;
            this.grpHavalimani.Text = "Havalimanı Bilgileri";
            //
            // txtHavKod
            //
            this.txtHavKod.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtHavKod.MaxLength = 3;
            this.txtHavKod.Location = new System.Drawing.Point(150, 36);
            this.txtHavKod.Name = "txtHavKod";
            this.txtHavKod.Size = new System.Drawing.Size(226, 27);
            this.txtHavKod.TabIndex = 0;
            //
            // lblHavKod
            //
            this.lblHavKod.AutoSize = true;
            this.lblHavKod.Location = new System.Drawing.Point(16, 41);
            this.lblHavKod.Name = "lblHavKod";
            this.lblHavKod.Text = "IATA Kodu:";
            //
            // txtHavAd
            //
            this.txtHavAd.Location = new System.Drawing.Point(150, 80);
            this.txtHavAd.Name = "txtHavAd";
            this.txtHavAd.Size = new System.Drawing.Size(226, 27);
            this.txtHavAd.TabIndex = 1;
            //
            // lblHavAd
            //
            this.lblHavAd.AutoSize = true;
            this.lblHavAd.Location = new System.Drawing.Point(16, 85);
            this.lblHavAd.Name = "lblHavAd";
            this.lblHavAd.Text = "Havalimanı Adı:";
            //
            // txtHavSehir
            //
            this.txtHavSehir.Location = new System.Drawing.Point(150, 124);
            this.txtHavSehir.Name = "txtHavSehir";
            this.txtHavSehir.Size = new System.Drawing.Size(226, 27);
            this.txtHavSehir.TabIndex = 2;
            //
            // lblHavSehir
            //
            this.lblHavSehir.AutoSize = true;
            this.lblHavSehir.Location = new System.Drawing.Point(16, 129);
            this.lblHavSehir.Name = "lblHavSehir";
            this.lblHavSehir.Text = "Şehir:";
            //
            // btnHavEkle
            //
            this.btnHavEkle.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.btnHavEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHavEkle.FlatAppearance.BorderSize = 0;
            this.btnHavEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHavEkle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnHavEkle.ForeColor = System.Drawing.Color.White;
            this.btnHavEkle.Location = new System.Drawing.Point(16, 360);
            this.btnHavEkle.Name = "btnHavEkle";
            this.btnHavEkle.Size = new System.Drawing.Size(174, 40);
            this.btnHavEkle.TabIndex = 3;
            this.btnHavEkle.Text = "Ekle";
            this.btnHavEkle.UseVisualStyleBackColor = false;
            this.btnHavEkle.Click += new System.EventHandler(this.btnHavEkle_Click);
            //
            // btnHavGuncelle
            //
            this.btnHavGuncelle.BackColor = System.Drawing.Color.FromArgb(41, 128, 185);
            this.btnHavGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHavGuncelle.FlatAppearance.BorderSize = 0;
            this.btnHavGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHavGuncelle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnHavGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnHavGuncelle.Location = new System.Drawing.Point(204, 360);
            this.btnHavGuncelle.Name = "btnHavGuncelle";
            this.btnHavGuncelle.Size = new System.Drawing.Size(174, 40);
            this.btnHavGuncelle.TabIndex = 4;
            this.btnHavGuncelle.Text = "Güncelle";
            this.btnHavGuncelle.UseVisualStyleBackColor = false;
            this.btnHavGuncelle.Click += new System.EventHandler(this.btnHavGuncelle_Click);
            //
            // btnHavSil
            //
            this.btnHavSil.BackColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.btnHavSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHavSil.FlatAppearance.BorderSize = 0;
            this.btnHavSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHavSil.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnHavSil.ForeColor = System.Drawing.Color.White;
            this.btnHavSil.Location = new System.Drawing.Point(16, 412);
            this.btnHavSil.Name = "btnHavSil";
            this.btnHavSil.Size = new System.Drawing.Size(174, 40);
            this.btnHavSil.TabIndex = 5;
            this.btnHavSil.Text = "Sil";
            this.btnHavSil.UseVisualStyleBackColor = false;
            this.btnHavSil.Click += new System.EventHandler(this.btnHavSil_Click);
            //
            // btnHavTemizle
            //
            this.btnHavTemizle.BackColor = System.Drawing.Color.FromArgb(127, 140, 141);
            this.btnHavTemizle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHavTemizle.FlatAppearance.BorderSize = 0;
            this.btnHavTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHavTemizle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnHavTemizle.ForeColor = System.Drawing.Color.White;
            this.btnHavTemizle.Location = new System.Drawing.Point(204, 412);
            this.btnHavTemizle.Name = "btnHavTemizle";
            this.btnHavTemizle.Size = new System.Drawing.Size(174, 40);
            this.btnHavTemizle.TabIndex = 6;
            this.btnHavTemizle.Text = "Temizle";
            this.btnHavTemizle.UseVisualStyleBackColor = false;
            this.btnHavTemizle.Click += new System.EventHandler(this.btnHavTemizle_Click);
            //
            // lblHavNot
            //
            this.lblHavNot.AutoSize = true;
            this.lblHavNot.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Italic);
            this.lblHavNot.ForeColor = System.Drawing.Color.DimGray;
            this.lblHavNot.Location = new System.Drawing.Point(16, 478);
            this.lblHavNot.Name = "lblHavNot";
            this.lblHavNot.Text = "Güncelleme veya silme için listeden bir kayıt seçin.";
            //
            // tpYolcular
            //
            this.tpYolcular.Controls.Add(this.dgvYolcu);
            this.tpYolcular.Controls.Add(this.grpYolcu);
            this.tpYolcular.Location = new System.Drawing.Point(4, 31);
            this.tpYolcular.Name = "tpYolcular";
            this.tpYolcular.Size = new System.Drawing.Size(1248, 637);
            this.tpYolcular.TabIndex = 2;
            this.tpYolcular.Text = "Yolcular";
            this.tpYolcular.UseVisualStyleBackColor = true;
            //
            // dgvYolcu
            //
            this.dgvYolcu.AllowUserToAddRows = false;
            this.dgvYolcu.AllowUserToDeleteRows = false;
            this.dgvYolcu.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvYolcu.BackgroundColor = System.Drawing.Color.White;
            this.dgvYolcu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvYolcu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvYolcu.Location = new System.Drawing.Point(12, 14);
            this.dgvYolcu.MultiSelect = false;
            this.dgvYolcu.Name = "dgvYolcu";
            this.dgvYolcu.ReadOnly = true;
            this.dgvYolcu.RowHeadersVisible = false;
            this.dgvYolcu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvYolcu.Size = new System.Drawing.Size(822, 604);
            this.dgvYolcu.TabIndex = 0;
            this.dgvYolcu.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvYolcu_CellClick);
            //
            // grpYolcu
            //
            this.grpYolcu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpYolcu.Controls.Add(this.lblYolcuNot);
            this.grpYolcu.Controls.Add(this.btnYolcuTemizle);
            this.grpYolcu.Controls.Add(this.btnYolcuSil);
            this.grpYolcu.Controls.Add(this.btnYolcuGuncelle);
            this.grpYolcu.Controls.Add(this.btnYolcuEkle);
            this.grpYolcu.Controls.Add(this.txtYolcuEmail);
            this.grpYolcu.Controls.Add(this.lblYolcuEmail);
            this.grpYolcu.Controls.Add(this.txtYolcuTelefon);
            this.grpYolcu.Controls.Add(this.lblYolcuTelefon);
            this.grpYolcu.Controls.Add(this.cmbYolcuCinsiyet);
            this.grpYolcu.Controls.Add(this.lblYolcuCinsiyet);
            this.grpYolcu.Controls.Add(this.dtpYolcuDogum);
            this.grpYolcu.Controls.Add(this.lblYolcuDogum);
            this.grpYolcu.Controls.Add(this.txtYolcuSoyad);
            this.grpYolcu.Controls.Add(this.lblYolcuSoyad);
            this.grpYolcu.Controls.Add(this.txtYolcuAd);
            this.grpYolcu.Controls.Add(this.lblYolcuAd);
            this.grpYolcu.Controls.Add(this.txtYolcuTc);
            this.grpYolcu.Controls.Add(this.lblYolcuTc);
            this.grpYolcu.Location = new System.Drawing.Point(846, 14);
            this.grpYolcu.Name = "grpYolcu";
            this.grpYolcu.Size = new System.Drawing.Size(394, 604);
            this.grpYolcu.TabIndex = 1;
            this.grpYolcu.TabStop = false;
            this.grpYolcu.Text = "Yolcu Bilgileri";
            //
            // txtYolcuTc
            //
            this.txtYolcuTc.MaxLength = 11;
            this.txtYolcuTc.Location = new System.Drawing.Point(150, 36);
            this.txtYolcuTc.Name = "txtYolcuTc";
            this.txtYolcuTc.Size = new System.Drawing.Size(226, 27);
            this.txtYolcuTc.TabIndex = 0;
            //
            // lblYolcuTc
            //
            this.lblYolcuTc.AutoSize = true;
            this.lblYolcuTc.Location = new System.Drawing.Point(16, 41);
            this.lblYolcuTc.Name = "lblYolcuTc";
            this.lblYolcuTc.Text = "T.C. Kimlik No:";
            //
            // txtYolcuAd
            //
            this.txtYolcuAd.MaxLength = 30;
            this.txtYolcuAd.Location = new System.Drawing.Point(150, 80);
            this.txtYolcuAd.Name = "txtYolcuAd";
            this.txtYolcuAd.Size = new System.Drawing.Size(226, 27);
            this.txtYolcuAd.TabIndex = 1;
            //
            // lblYolcuAd
            //
            this.lblYolcuAd.AutoSize = true;
            this.lblYolcuAd.Location = new System.Drawing.Point(16, 85);
            this.lblYolcuAd.Name = "lblYolcuAd";
            this.lblYolcuAd.Text = "Ad:";
            //
            // txtYolcuSoyad
            //
            this.txtYolcuSoyad.MaxLength = 30;
            this.txtYolcuSoyad.Location = new System.Drawing.Point(150, 124);
            this.txtYolcuSoyad.Name = "txtYolcuSoyad";
            this.txtYolcuSoyad.Size = new System.Drawing.Size(226, 27);
            this.txtYolcuSoyad.TabIndex = 2;
            //
            // lblYolcuSoyad
            //
            this.lblYolcuSoyad.AutoSize = true;
            this.lblYolcuSoyad.Location = new System.Drawing.Point(16, 129);
            this.lblYolcuSoyad.Name = "lblYolcuSoyad";
            this.lblYolcuSoyad.Text = "Soyad:";
            //
            // dtpYolcuDogum
            //
            this.dtpYolcuDogum.CustomFormat = "dd.MM.yyyy";
            this.dtpYolcuDogum.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpYolcuDogum.Location = new System.Drawing.Point(150, 168);
            this.dtpYolcuDogum.Name = "dtpYolcuDogum";
            this.dtpYolcuDogum.Size = new System.Drawing.Size(226, 28);
            this.dtpYolcuDogum.TabIndex = 3;
            //
            // lblYolcuDogum
            //
            this.lblYolcuDogum.AutoSize = true;
            this.lblYolcuDogum.Location = new System.Drawing.Point(16, 173);
            this.lblYolcuDogum.Name = "lblYolcuDogum";
            this.lblYolcuDogum.Text = "Doğum Tarihi:";
            //
            // cmbYolcuCinsiyet
            //
            this.cmbYolcuCinsiyet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbYolcuCinsiyet.FormattingEnabled = true;
            this.cmbYolcuCinsiyet.Location = new System.Drawing.Point(150, 212);
            this.cmbYolcuCinsiyet.Name = "cmbYolcuCinsiyet";
            this.cmbYolcuCinsiyet.Size = new System.Drawing.Size(226, 28);
            this.cmbYolcuCinsiyet.TabIndex = 4;
            //
            // lblYolcuCinsiyet
            //
            this.lblYolcuCinsiyet.AutoSize = true;
            this.lblYolcuCinsiyet.Location = new System.Drawing.Point(16, 217);
            this.lblYolcuCinsiyet.Name = "lblYolcuCinsiyet";
            this.lblYolcuCinsiyet.Text = "Cinsiyet (E/K):";
            //
            // txtYolcuTelefon
            //
            this.txtYolcuTelefon.MaxLength = 15;
            this.txtYolcuTelefon.Location = new System.Drawing.Point(150, 256);
            this.txtYolcuTelefon.Name = "txtYolcuTelefon";
            this.txtYolcuTelefon.Size = new System.Drawing.Size(226, 27);
            this.txtYolcuTelefon.TabIndex = 5;
            //
            // lblYolcuTelefon
            //
            this.lblYolcuTelefon.AutoSize = true;
            this.lblYolcuTelefon.Location = new System.Drawing.Point(16, 261);
            this.lblYolcuTelefon.Name = "lblYolcuTelefon";
            this.lblYolcuTelefon.Text = "Telefon:";
            //
            // txtYolcuEmail
            //
            this.txtYolcuEmail.MaxLength = 60;
            this.txtYolcuEmail.Location = new System.Drawing.Point(150, 300);
            this.txtYolcuEmail.Name = "txtYolcuEmail";
            this.txtYolcuEmail.Size = new System.Drawing.Size(226, 27);
            this.txtYolcuEmail.TabIndex = 6;
            //
            // lblYolcuEmail
            //
            this.lblYolcuEmail.AutoSize = true;
            this.lblYolcuEmail.Location = new System.Drawing.Point(16, 305);
            this.lblYolcuEmail.Name = "lblYolcuEmail";
            this.lblYolcuEmail.Text = "E-posta:";
            //
            // btnYolcuEkle
            //
            this.btnYolcuEkle.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.btnYolcuEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYolcuEkle.FlatAppearance.BorderSize = 0;
            this.btnYolcuEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYolcuEkle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnYolcuEkle.ForeColor = System.Drawing.Color.White;
            this.btnYolcuEkle.Location = new System.Drawing.Point(16, 360);
            this.btnYolcuEkle.Name = "btnYolcuEkle";
            this.btnYolcuEkle.Size = new System.Drawing.Size(174, 40);
            this.btnYolcuEkle.TabIndex = 7;
            this.btnYolcuEkle.Text = "Ekle";
            this.btnYolcuEkle.UseVisualStyleBackColor = false;
            this.btnYolcuEkle.Click += new System.EventHandler(this.btnYolcuEkle_Click);
            //
            // btnYolcuGuncelle
            //
            this.btnYolcuGuncelle.BackColor = System.Drawing.Color.FromArgb(41, 128, 185);
            this.btnYolcuGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYolcuGuncelle.FlatAppearance.BorderSize = 0;
            this.btnYolcuGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYolcuGuncelle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnYolcuGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnYolcuGuncelle.Location = new System.Drawing.Point(204, 360);
            this.btnYolcuGuncelle.Name = "btnYolcuGuncelle";
            this.btnYolcuGuncelle.Size = new System.Drawing.Size(174, 40);
            this.btnYolcuGuncelle.TabIndex = 8;
            this.btnYolcuGuncelle.Text = "Güncelle";
            this.btnYolcuGuncelle.UseVisualStyleBackColor = false;
            this.btnYolcuGuncelle.Click += new System.EventHandler(this.btnYolcuGuncelle_Click);
            //
            // btnYolcuSil
            //
            this.btnYolcuSil.BackColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.btnYolcuSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYolcuSil.FlatAppearance.BorderSize = 0;
            this.btnYolcuSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYolcuSil.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnYolcuSil.ForeColor = System.Drawing.Color.White;
            this.btnYolcuSil.Location = new System.Drawing.Point(16, 412);
            this.btnYolcuSil.Name = "btnYolcuSil";
            this.btnYolcuSil.Size = new System.Drawing.Size(174, 40);
            this.btnYolcuSil.TabIndex = 9;
            this.btnYolcuSil.Text = "Sil";
            this.btnYolcuSil.UseVisualStyleBackColor = false;
            this.btnYolcuSil.Click += new System.EventHandler(this.btnYolcuSil_Click);
            //
            // btnYolcuTemizle
            //
            this.btnYolcuTemizle.BackColor = System.Drawing.Color.FromArgb(127, 140, 141);
            this.btnYolcuTemizle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYolcuTemizle.FlatAppearance.BorderSize = 0;
            this.btnYolcuTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYolcuTemizle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnYolcuTemizle.ForeColor = System.Drawing.Color.White;
            this.btnYolcuTemizle.Location = new System.Drawing.Point(204, 412);
            this.btnYolcuTemizle.Name = "btnYolcuTemizle";
            this.btnYolcuTemizle.Size = new System.Drawing.Size(174, 40);
            this.btnYolcuTemizle.TabIndex = 10;
            this.btnYolcuTemizle.Text = "Temizle";
            this.btnYolcuTemizle.UseVisualStyleBackColor = false;
            this.btnYolcuTemizle.Click += new System.EventHandler(this.btnYolcuTemizle_Click);
            //
            // lblYolcuNot
            //
            this.lblYolcuNot.AutoSize = true;
            this.lblYolcuNot.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Italic);
            this.lblYolcuNot.ForeColor = System.Drawing.Color.DimGray;
            this.lblYolcuNot.Location = new System.Drawing.Point(16, 478);
            this.lblYolcuNot.Name = "lblYolcuNot";
            this.lblYolcuNot.Text = "Güncelleme veya silme için listeden bir kayıt seçin.";
            //
            // tpRezervasyonlar
            //
            this.tpRezervasyonlar.Controls.Add(this.dgvRezervasyon);
            this.tpRezervasyonlar.Controls.Add(this.grpRezervasyon);
            this.tpRezervasyonlar.Location = new System.Drawing.Point(4, 31);
            this.tpRezervasyonlar.Name = "tpRezervasyonlar";
            this.tpRezervasyonlar.Size = new System.Drawing.Size(1248, 637);
            this.tpRezervasyonlar.TabIndex = 3;
            this.tpRezervasyonlar.Text = "Rezervasyonlar";
            this.tpRezervasyonlar.UseVisualStyleBackColor = true;
            //
            // dgvRezervasyon
            //
            this.dgvRezervasyon.AllowUserToAddRows = false;
            this.dgvRezervasyon.AllowUserToDeleteRows = false;
            this.dgvRezervasyon.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRezervasyon.BackgroundColor = System.Drawing.Color.White;
            this.dgvRezervasyon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvRezervasyon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvRezervasyon.Location = new System.Drawing.Point(12, 14);
            this.dgvRezervasyon.MultiSelect = false;
            this.dgvRezervasyon.Name = "dgvRezervasyon";
            this.dgvRezervasyon.ReadOnly = true;
            this.dgvRezervasyon.RowHeadersVisible = false;
            this.dgvRezervasyon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRezervasyon.Size = new System.Drawing.Size(822, 604);
            this.dgvRezervasyon.TabIndex = 0;
            this.dgvRezervasyon.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRezervasyon_CellClick);
            //
            // grpRezervasyon
            //
            this.grpRezervasyon.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpRezervasyon.Controls.Add(this.lblRezNot);
            this.grpRezervasyon.Controls.Add(this.btnRezTemizle);
            this.grpRezervasyon.Controls.Add(this.btnRezSil);
            this.grpRezervasyon.Controls.Add(this.btnRezGuncelle);
            this.grpRezervasyon.Controls.Add(this.btnRezEkle);
            this.grpRezervasyon.Controls.Add(this.cmbRezervasyonDurum);
            this.grpRezervasyon.Controls.Add(this.lblRezDurum);
            this.grpRezervasyon.Controls.Add(this.cmbRezervasyonUcus);
            this.grpRezervasyon.Controls.Add(this.lblRezUcus);
            this.grpRezervasyon.Controls.Add(this.cmbRezervasyonYolcu);
            this.grpRezervasyon.Controls.Add(this.lblRezYolcu);
            this.grpRezervasyon.Controls.Add(this.txtRezervasyonPnr);
            this.grpRezervasyon.Controls.Add(this.lblRezPnr);
            this.grpRezervasyon.Location = new System.Drawing.Point(846, 14);
            this.grpRezervasyon.Name = "grpRezervasyon";
            this.grpRezervasyon.Size = new System.Drawing.Size(394, 604);
            this.grpRezervasyon.TabIndex = 1;
            this.grpRezervasyon.TabStop = false;
            this.grpRezervasyon.Text = "Rezervasyon Bilgileri";
            //
            // txtRezervasyonPnr
            //
            this.txtRezervasyonPnr.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtRezervasyonPnr.MaxLength = 6;
            this.txtRezervasyonPnr.Location = new System.Drawing.Point(150, 36);
            this.txtRezervasyonPnr.Name = "txtRezervasyonPnr";
            this.txtRezervasyonPnr.Size = new System.Drawing.Size(226, 27);
            this.txtRezervasyonPnr.TabIndex = 0;
            //
            // lblRezPnr
            //
            this.lblRezPnr.AutoSize = true;
            this.lblRezPnr.Location = new System.Drawing.Point(16, 41);
            this.lblRezPnr.Name = "lblRezPnr";
            this.lblRezPnr.Text = "PNR Kodu:";
            //
            // cmbRezervasyonYolcu
            //
            this.cmbRezervasyonYolcu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRezervasyonYolcu.FormattingEnabled = true;
            this.cmbRezervasyonYolcu.Location = new System.Drawing.Point(150, 80);
            this.cmbRezervasyonYolcu.Name = "cmbRezervasyonYolcu";
            this.cmbRezervasyonYolcu.Size = new System.Drawing.Size(226, 28);
            this.cmbRezervasyonYolcu.TabIndex = 1;
            //
            // lblRezYolcu
            //
            this.lblRezYolcu.AutoSize = true;
            this.lblRezYolcu.Location = new System.Drawing.Point(16, 85);
            this.lblRezYolcu.Name = "lblRezYolcu";
            this.lblRezYolcu.Text = "Yolcu:";
            //
            // cmbRezervasyonUcus
            //
            this.cmbRezervasyonUcus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRezervasyonUcus.FormattingEnabled = true;
            this.cmbRezervasyonUcus.Location = new System.Drawing.Point(150, 124);
            this.cmbRezervasyonUcus.Name = "cmbRezervasyonUcus";
            this.cmbRezervasyonUcus.Size = new System.Drawing.Size(226, 28);
            this.cmbRezervasyonUcus.TabIndex = 2;
            //
            // lblRezUcus
            //
            this.lblRezUcus.AutoSize = true;
            this.lblRezUcus.Location = new System.Drawing.Point(16, 129);
            this.lblRezUcus.Name = "lblRezUcus";
            this.lblRezUcus.Text = "Uçuş:";
            //
            // cmbRezervasyonDurum
            //
            this.cmbRezervasyonDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRezervasyonDurum.FormattingEnabled = true;
            this.cmbRezervasyonDurum.Location = new System.Drawing.Point(150, 168);
            this.cmbRezervasyonDurum.Name = "cmbRezervasyonDurum";
            this.cmbRezervasyonDurum.Size = new System.Drawing.Size(226, 28);
            this.cmbRezervasyonDurum.TabIndex = 3;
            //
            // lblRezDurum
            //
            this.lblRezDurum.AutoSize = true;
            this.lblRezDurum.Location = new System.Drawing.Point(16, 173);
            this.lblRezDurum.Name = "lblRezDurum";
            this.lblRezDurum.Text = "Durum:";
            //
            // btnRezEkle
            //
            this.btnRezEkle.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.btnRezEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRezEkle.FlatAppearance.BorderSize = 0;
            this.btnRezEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRezEkle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRezEkle.ForeColor = System.Drawing.Color.White;
            this.btnRezEkle.Location = new System.Drawing.Point(16, 360);
            this.btnRezEkle.Name = "btnRezEkle";
            this.btnRezEkle.Size = new System.Drawing.Size(174, 40);
            this.btnRezEkle.TabIndex = 4;
            this.btnRezEkle.Text = "Ekle";
            this.btnRezEkle.UseVisualStyleBackColor = false;
            this.btnRezEkle.Click += new System.EventHandler(this.btnRezEkle_Click);
            //
            // btnRezGuncelle
            //
            this.btnRezGuncelle.BackColor = System.Drawing.Color.FromArgb(41, 128, 185);
            this.btnRezGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRezGuncelle.FlatAppearance.BorderSize = 0;
            this.btnRezGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRezGuncelle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRezGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnRezGuncelle.Location = new System.Drawing.Point(204, 360);
            this.btnRezGuncelle.Name = "btnRezGuncelle";
            this.btnRezGuncelle.Size = new System.Drawing.Size(174, 40);
            this.btnRezGuncelle.TabIndex = 5;
            this.btnRezGuncelle.Text = "Güncelle";
            this.btnRezGuncelle.UseVisualStyleBackColor = false;
            this.btnRezGuncelle.Click += new System.EventHandler(this.btnRezGuncelle_Click);
            //
            // btnRezSil
            //
            this.btnRezSil.BackColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.btnRezSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRezSil.FlatAppearance.BorderSize = 0;
            this.btnRezSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRezSil.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRezSil.ForeColor = System.Drawing.Color.White;
            this.btnRezSil.Location = new System.Drawing.Point(16, 412);
            this.btnRezSil.Name = "btnRezSil";
            this.btnRezSil.Size = new System.Drawing.Size(174, 40);
            this.btnRezSil.TabIndex = 6;
            this.btnRezSil.Text = "Sil";
            this.btnRezSil.UseVisualStyleBackColor = false;
            this.btnRezSil.Click += new System.EventHandler(this.btnRezSil_Click);
            //
            // btnRezTemizle
            //
            this.btnRezTemizle.BackColor = System.Drawing.Color.FromArgb(127, 140, 141);
            this.btnRezTemizle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRezTemizle.FlatAppearance.BorderSize = 0;
            this.btnRezTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRezTemizle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRezTemizle.ForeColor = System.Drawing.Color.White;
            this.btnRezTemizle.Location = new System.Drawing.Point(204, 412);
            this.btnRezTemizle.Name = "btnRezTemizle";
            this.btnRezTemizle.Size = new System.Drawing.Size(174, 40);
            this.btnRezTemizle.TabIndex = 7;
            this.btnRezTemizle.Text = "Temizle";
            this.btnRezTemizle.UseVisualStyleBackColor = false;
            this.btnRezTemizle.Click += new System.EventHandler(this.btnRezTemizle_Click);
            //
            // lblRezNot
            //
            this.lblRezNot.AutoSize = true;
            this.lblRezNot.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Italic);
            this.lblRezNot.ForeColor = System.Drawing.Color.DimGray;
            this.lblRezNot.Location = new System.Drawing.Point(16, 478);
            this.lblRezNot.Name = "lblRezNot";
            this.lblRezNot.Text = "Güncelleme veya silme için listeden bir kayıt seçin.";
            //
            // tpBiletler
            //
            this.tpBiletler.Controls.Add(this.dgvBilet);
            this.tpBiletler.Controls.Add(this.grpBilet);
            this.tpBiletler.Location = new System.Drawing.Point(4, 31);
            this.tpBiletler.Name = "tpBiletler";
            this.tpBiletler.Size = new System.Drawing.Size(1248, 637);
            this.tpBiletler.TabIndex = 4;
            this.tpBiletler.Text = "Biletler";
            this.tpBiletler.UseVisualStyleBackColor = true;
            //
            // dgvBilet
            //
            this.dgvBilet.AllowUserToAddRows = false;
            this.dgvBilet.AllowUserToDeleteRows = false;
            this.dgvBilet.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvBilet.BackgroundColor = System.Drawing.Color.White;
            this.dgvBilet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvBilet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvBilet.Location = new System.Drawing.Point(12, 14);
            this.dgvBilet.MultiSelect = false;
            this.dgvBilet.Name = "dgvBilet";
            this.dgvBilet.ReadOnly = true;
            this.dgvBilet.RowHeadersVisible = false;
            this.dgvBilet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBilet.Size = new System.Drawing.Size(822, 604);
            this.dgvBilet.TabIndex = 0;
            this.dgvBilet.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBilet_CellClick);
            //
            // grpBilet
            //
            this.grpBilet.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpBilet.Controls.Add(this.lblBiletNot);
            this.grpBilet.Controls.Add(this.btnBiletTemizle);
            this.grpBilet.Controls.Add(this.btnBiletSil);
            this.grpBilet.Controls.Add(this.btnBiletGuncelle);
            this.grpBilet.Controls.Add(this.btnBiletEkle);
            this.grpBilet.Controls.Add(this.numBiletFiyat);
            this.grpBilet.Controls.Add(this.lblBiletFiyat);
            this.grpBilet.Controls.Add(this.cmbBiletSinif);
            this.grpBilet.Controls.Add(this.lblBiletSinif);
            this.grpBilet.Controls.Add(this.txtBiletKoltuk);
            this.grpBilet.Controls.Add(this.lblBiletKoltuk);
            this.grpBilet.Controls.Add(this.cmbBiletRezervasyon);
            this.grpBilet.Controls.Add(this.lblBiletRez);
            this.grpBilet.Location = new System.Drawing.Point(846, 14);
            this.grpBilet.Name = "grpBilet";
            this.grpBilet.Size = new System.Drawing.Size(394, 604);
            this.grpBilet.TabIndex = 1;
            this.grpBilet.TabStop = false;
            this.grpBilet.Text = "Bilet Bilgileri";
            //
            // cmbBiletRezervasyon
            //
            this.cmbBiletRezervasyon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBiletRezervasyon.FormattingEnabled = true;
            this.cmbBiletRezervasyon.Location = new System.Drawing.Point(150, 36);
            this.cmbBiletRezervasyon.Name = "cmbBiletRezervasyon";
            this.cmbBiletRezervasyon.Size = new System.Drawing.Size(226, 28);
            this.cmbBiletRezervasyon.TabIndex = 0;
            //
            // lblBiletRez
            //
            this.lblBiletRez.AutoSize = true;
            this.lblBiletRez.Location = new System.Drawing.Point(16, 41);
            this.lblBiletRez.Name = "lblBiletRez";
            this.lblBiletRez.Text = "Rezervasyon:";
            //
            // txtBiletKoltuk
            //
            this.txtBiletKoltuk.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtBiletKoltuk.MaxLength = 4;
            this.txtBiletKoltuk.Location = new System.Drawing.Point(150, 80);
            this.txtBiletKoltuk.Name = "txtBiletKoltuk";
            this.txtBiletKoltuk.Size = new System.Drawing.Size(226, 27);
            this.txtBiletKoltuk.TabIndex = 1;
            //
            // lblBiletKoltuk
            //
            this.lblBiletKoltuk.AutoSize = true;
            this.lblBiletKoltuk.Location = new System.Drawing.Point(16, 85);
            this.lblBiletKoltuk.Name = "lblBiletKoltuk";
            this.lblBiletKoltuk.Text = "Koltuk No:";
            //
            // cmbBiletSinif
            //
            this.cmbBiletSinif.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBiletSinif.FormattingEnabled = true;
            this.cmbBiletSinif.Location = new System.Drawing.Point(150, 124);
            this.cmbBiletSinif.Name = "cmbBiletSinif";
            this.cmbBiletSinif.Size = new System.Drawing.Size(226, 28);
            this.cmbBiletSinif.TabIndex = 2;
            //
            // lblBiletSinif
            //
            this.lblBiletSinif.AutoSize = true;
            this.lblBiletSinif.Location = new System.Drawing.Point(16, 129);
            this.lblBiletSinif.Name = "lblBiletSinif";
            this.lblBiletSinif.Text = "Sınıf:";
            //
            // numBiletFiyat
            //
            this.numBiletFiyat.DecimalPlaces = 2;
            this.numBiletFiyat.Maximum = 1000000;
            this.numBiletFiyat.Location = new System.Drawing.Point(150, 168);
            this.numBiletFiyat.Name = "numBiletFiyat";
            this.numBiletFiyat.Size = new System.Drawing.Size(226, 27);
            this.numBiletFiyat.TabIndex = 3;
            //
            // lblBiletFiyat
            //
            this.lblBiletFiyat.AutoSize = true;
            this.lblBiletFiyat.Location = new System.Drawing.Point(16, 173);
            this.lblBiletFiyat.Name = "lblBiletFiyat";
            this.lblBiletFiyat.Text = "Fiyat (TL):";
            //
            // btnBiletEkle
            //
            this.btnBiletEkle.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.btnBiletEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBiletEkle.FlatAppearance.BorderSize = 0;
            this.btnBiletEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBiletEkle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnBiletEkle.ForeColor = System.Drawing.Color.White;
            this.btnBiletEkle.Location = new System.Drawing.Point(16, 360);
            this.btnBiletEkle.Name = "btnBiletEkle";
            this.btnBiletEkle.Size = new System.Drawing.Size(174, 40);
            this.btnBiletEkle.TabIndex = 4;
            this.btnBiletEkle.Text = "Ekle";
            this.btnBiletEkle.UseVisualStyleBackColor = false;
            this.btnBiletEkle.Click += new System.EventHandler(this.btnBiletEkle_Click);
            //
            // btnBiletGuncelle
            //
            this.btnBiletGuncelle.BackColor = System.Drawing.Color.FromArgb(41, 128, 185);
            this.btnBiletGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBiletGuncelle.FlatAppearance.BorderSize = 0;
            this.btnBiletGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBiletGuncelle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnBiletGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnBiletGuncelle.Location = new System.Drawing.Point(204, 360);
            this.btnBiletGuncelle.Name = "btnBiletGuncelle";
            this.btnBiletGuncelle.Size = new System.Drawing.Size(174, 40);
            this.btnBiletGuncelle.TabIndex = 5;
            this.btnBiletGuncelle.Text = "Güncelle";
            this.btnBiletGuncelle.UseVisualStyleBackColor = false;
            this.btnBiletGuncelle.Click += new System.EventHandler(this.btnBiletGuncelle_Click);
            //
            // btnBiletSil
            //
            this.btnBiletSil.BackColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.btnBiletSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBiletSil.FlatAppearance.BorderSize = 0;
            this.btnBiletSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBiletSil.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnBiletSil.ForeColor = System.Drawing.Color.White;
            this.btnBiletSil.Location = new System.Drawing.Point(16, 412);
            this.btnBiletSil.Name = "btnBiletSil";
            this.btnBiletSil.Size = new System.Drawing.Size(174, 40);
            this.btnBiletSil.TabIndex = 6;
            this.btnBiletSil.Text = "Sil";
            this.btnBiletSil.UseVisualStyleBackColor = false;
            this.btnBiletSil.Click += new System.EventHandler(this.btnBiletSil_Click);
            //
            // btnBiletTemizle
            //
            this.btnBiletTemizle.BackColor = System.Drawing.Color.FromArgb(127, 140, 141);
            this.btnBiletTemizle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBiletTemizle.FlatAppearance.BorderSize = 0;
            this.btnBiletTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBiletTemizle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnBiletTemizle.ForeColor = System.Drawing.Color.White;
            this.btnBiletTemizle.Location = new System.Drawing.Point(204, 412);
            this.btnBiletTemizle.Name = "btnBiletTemizle";
            this.btnBiletTemizle.Size = new System.Drawing.Size(174, 40);
            this.btnBiletTemizle.TabIndex = 7;
            this.btnBiletTemizle.Text = "Temizle";
            this.btnBiletTemizle.UseVisualStyleBackColor = false;
            this.btnBiletTemizle.Click += new System.EventHandler(this.btnBiletTemizle_Click);
            //
            // lblBiletNot
            //
            this.lblBiletNot.AutoSize = true;
            this.lblBiletNot.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Italic);
            this.lblBiletNot.ForeColor = System.Drawing.Color.DimGray;
            this.lblBiletNot.Location = new System.Drawing.Point(16, 478);
            this.lblBiletNot.Name = "lblBiletNot";
            this.lblBiletNot.Text = "Güncelleme veya silme için listeden bir kayıt seçin.";
            //
            // tpOdemeler
            //
            this.tpOdemeler.Controls.Add(this.dgvOdeme);
            this.tpOdemeler.Controls.Add(this.grpOdeme);
            this.tpOdemeler.Location = new System.Drawing.Point(4, 31);
            this.tpOdemeler.Name = "tpOdemeler";
            this.tpOdemeler.Size = new System.Drawing.Size(1248, 637);
            this.tpOdemeler.TabIndex = 5;
            this.tpOdemeler.Text = "Ödemeler";
            this.tpOdemeler.UseVisualStyleBackColor = true;
            //
            // dgvOdeme
            //
            this.dgvOdeme.AllowUserToAddRows = false;
            this.dgvOdeme.AllowUserToDeleteRows = false;
            this.dgvOdeme.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvOdeme.BackgroundColor = System.Drawing.Color.White;
            this.dgvOdeme.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvOdeme.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvOdeme.Location = new System.Drawing.Point(12, 14);
            this.dgvOdeme.MultiSelect = false;
            this.dgvOdeme.Name = "dgvOdeme";
            this.dgvOdeme.ReadOnly = true;
            this.dgvOdeme.RowHeadersVisible = false;
            this.dgvOdeme.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOdeme.Size = new System.Drawing.Size(822, 604);
            this.dgvOdeme.TabIndex = 0;
            this.dgvOdeme.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOdeme_CellClick);
            //
            // grpOdeme
            //
            this.grpOdeme.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpOdeme.Controls.Add(this.lblOdemeNot);
            this.grpOdeme.Controls.Add(this.btnOdemeTemizle);
            this.grpOdeme.Controls.Add(this.btnOdemeSil);
            this.grpOdeme.Controls.Add(this.btnOdemeGuncelle);
            this.grpOdeme.Controls.Add(this.btnOdemeEkle);
            this.grpOdeme.Controls.Add(this.cmbOdemeTuru);
            this.grpOdeme.Controls.Add(this.lblOdemeTur);
            this.grpOdeme.Controls.Add(this.numOdemeTutar);
            this.grpOdeme.Controls.Add(this.lblOdemeTutar);
            this.grpOdeme.Controls.Add(this.cmbOdemeBilet);
            this.grpOdeme.Controls.Add(this.lblOdemeBilet);
            this.grpOdeme.Location = new System.Drawing.Point(846, 14);
            this.grpOdeme.Name = "grpOdeme";
            this.grpOdeme.Size = new System.Drawing.Size(394, 604);
            this.grpOdeme.TabIndex = 1;
            this.grpOdeme.TabStop = false;
            this.grpOdeme.Text = "Ödeme Bilgileri";
            //
            // cmbOdemeBilet
            //
            this.cmbOdemeBilet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOdemeBilet.FormattingEnabled = true;
            this.cmbOdemeBilet.Location = new System.Drawing.Point(150, 36);
            this.cmbOdemeBilet.Name = "cmbOdemeBilet";
            this.cmbOdemeBilet.Size = new System.Drawing.Size(226, 28);
            this.cmbOdemeBilet.TabIndex = 0;
            //
            // lblOdemeBilet
            //
            this.lblOdemeBilet.AutoSize = true;
            this.lblOdemeBilet.Location = new System.Drawing.Point(16, 41);
            this.lblOdemeBilet.Name = "lblOdemeBilet";
            this.lblOdemeBilet.Text = "Bilet:";
            //
            // numOdemeTutar
            //
            this.numOdemeTutar.DecimalPlaces = 2;
            this.numOdemeTutar.Maximum = 1000000;
            this.numOdemeTutar.Location = new System.Drawing.Point(150, 80);
            this.numOdemeTutar.Name = "numOdemeTutar";
            this.numOdemeTutar.Size = new System.Drawing.Size(226, 27);
            this.numOdemeTutar.TabIndex = 1;
            //
            // lblOdemeTutar
            //
            this.lblOdemeTutar.AutoSize = true;
            this.lblOdemeTutar.Location = new System.Drawing.Point(16, 85);
            this.lblOdemeTutar.Name = "lblOdemeTutar";
            this.lblOdemeTutar.Text = "Tutar (TL):";
            //
            // cmbOdemeTuru
            //
            this.cmbOdemeTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOdemeTuru.FormattingEnabled = true;
            this.cmbOdemeTuru.Location = new System.Drawing.Point(150, 124);
            this.cmbOdemeTuru.Name = "cmbOdemeTuru";
            this.cmbOdemeTuru.Size = new System.Drawing.Size(226, 28);
            this.cmbOdemeTuru.TabIndex = 2;
            //
            // lblOdemeTur
            //
            this.lblOdemeTur.AutoSize = true;
            this.lblOdemeTur.Location = new System.Drawing.Point(16, 129);
            this.lblOdemeTur.Name = "lblOdemeTur";
            this.lblOdemeTur.Text = "Ödeme Türü:";
            //
            // btnOdemeEkle
            //
            this.btnOdemeEkle.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.btnOdemeEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOdemeEkle.FlatAppearance.BorderSize = 0;
            this.btnOdemeEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOdemeEkle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnOdemeEkle.ForeColor = System.Drawing.Color.White;
            this.btnOdemeEkle.Location = new System.Drawing.Point(16, 360);
            this.btnOdemeEkle.Name = "btnOdemeEkle";
            this.btnOdemeEkle.Size = new System.Drawing.Size(174, 40);
            this.btnOdemeEkle.TabIndex = 3;
            this.btnOdemeEkle.Text = "Ekle";
            this.btnOdemeEkle.UseVisualStyleBackColor = false;
            this.btnOdemeEkle.Click += new System.EventHandler(this.btnOdemeEkle_Click);
            //
            // btnOdemeGuncelle
            //
            this.btnOdemeGuncelle.BackColor = System.Drawing.Color.FromArgb(41, 128, 185);
            this.btnOdemeGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOdemeGuncelle.FlatAppearance.BorderSize = 0;
            this.btnOdemeGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOdemeGuncelle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnOdemeGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnOdemeGuncelle.Location = new System.Drawing.Point(204, 360);
            this.btnOdemeGuncelle.Name = "btnOdemeGuncelle";
            this.btnOdemeGuncelle.Size = new System.Drawing.Size(174, 40);
            this.btnOdemeGuncelle.TabIndex = 4;
            this.btnOdemeGuncelle.Text = "Güncelle";
            this.btnOdemeGuncelle.UseVisualStyleBackColor = false;
            this.btnOdemeGuncelle.Click += new System.EventHandler(this.btnOdemeGuncelle_Click);
            //
            // btnOdemeSil
            //
            this.btnOdemeSil.BackColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.btnOdemeSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOdemeSil.FlatAppearance.BorderSize = 0;
            this.btnOdemeSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOdemeSil.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnOdemeSil.ForeColor = System.Drawing.Color.White;
            this.btnOdemeSil.Location = new System.Drawing.Point(16, 412);
            this.btnOdemeSil.Name = "btnOdemeSil";
            this.btnOdemeSil.Size = new System.Drawing.Size(174, 40);
            this.btnOdemeSil.TabIndex = 5;
            this.btnOdemeSil.Text = "Sil";
            this.btnOdemeSil.UseVisualStyleBackColor = false;
            this.btnOdemeSil.Click += new System.EventHandler(this.btnOdemeSil_Click);
            //
            // btnOdemeTemizle
            //
            this.btnOdemeTemizle.BackColor = System.Drawing.Color.FromArgb(127, 140, 141);
            this.btnOdemeTemizle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOdemeTemizle.FlatAppearance.BorderSize = 0;
            this.btnOdemeTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOdemeTemizle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnOdemeTemizle.ForeColor = System.Drawing.Color.White;
            this.btnOdemeTemizle.Location = new System.Drawing.Point(204, 412);
            this.btnOdemeTemizle.Name = "btnOdemeTemizle";
            this.btnOdemeTemizle.Size = new System.Drawing.Size(174, 40);
            this.btnOdemeTemizle.TabIndex = 6;
            this.btnOdemeTemizle.Text = "Temizle";
            this.btnOdemeTemizle.UseVisualStyleBackColor = false;
            this.btnOdemeTemizle.Click += new System.EventHandler(this.btnOdemeTemizle_Click);
            //
            // lblOdemeNot
            //
            this.lblOdemeNot.AutoSize = true;
            this.lblOdemeNot.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Italic);
            this.lblOdemeNot.ForeColor = System.Drawing.Color.DimGray;
            this.lblOdemeNot.Location = new System.Drawing.Point(16, 478);
            this.lblOdemeNot.Name = "lblOdemeNot";
            this.lblOdemeNot.Text = "Güncelleme veya silme için listeden bir kayıt seçin.";
            //
            // tpBagajlar
            //
            this.tpBagajlar.Controls.Add(this.dgvBagaj);
            this.tpBagajlar.Controls.Add(this.grpBagaj);
            this.tpBagajlar.Location = new System.Drawing.Point(4, 31);
            this.tpBagajlar.Name = "tpBagajlar";
            this.tpBagajlar.Size = new System.Drawing.Size(1248, 637);
            this.tpBagajlar.TabIndex = 6;
            this.tpBagajlar.Text = "Bagajlar";
            this.tpBagajlar.UseVisualStyleBackColor = true;
            //
            // dgvBagaj
            //
            this.dgvBagaj.AllowUserToAddRows = false;
            this.dgvBagaj.AllowUserToDeleteRows = false;
            this.dgvBagaj.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvBagaj.BackgroundColor = System.Drawing.Color.White;
            this.dgvBagaj.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvBagaj.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvBagaj.Location = new System.Drawing.Point(12, 14);
            this.dgvBagaj.MultiSelect = false;
            this.dgvBagaj.Name = "dgvBagaj";
            this.dgvBagaj.ReadOnly = true;
            this.dgvBagaj.RowHeadersVisible = false;
            this.dgvBagaj.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBagaj.Size = new System.Drawing.Size(822, 604);
            this.dgvBagaj.TabIndex = 0;
            this.dgvBagaj.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBagaj_CellClick);
            //
            // grpBagaj
            //
            this.grpBagaj.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpBagaj.Controls.Add(this.lblBagajNot);
            this.grpBagaj.Controls.Add(this.btnBagajTemizle);
            this.grpBagaj.Controls.Add(this.btnBagajSil);
            this.grpBagaj.Controls.Add(this.btnBagajGuncelle);
            this.grpBagaj.Controls.Add(this.btnBagajEkle);
            this.grpBagaj.Controls.Add(this.numBagajUcret);
            this.grpBagaj.Controls.Add(this.lblBagajUcret);
            this.grpBagaj.Controls.Add(this.cmbBagajTuru);
            this.grpBagaj.Controls.Add(this.lblBagajTur);
            this.grpBagaj.Controls.Add(this.numBagajAgirlik);
            this.grpBagaj.Controls.Add(this.lblBagajAgirlik);
            this.grpBagaj.Controls.Add(this.cmbBagajBilet);
            this.grpBagaj.Controls.Add(this.lblBagajBilet);
            this.grpBagaj.Location = new System.Drawing.Point(846, 14);
            this.grpBagaj.Name = "grpBagaj";
            this.grpBagaj.Size = new System.Drawing.Size(394, 604);
            this.grpBagaj.TabIndex = 1;
            this.grpBagaj.TabStop = false;
            this.grpBagaj.Text = "Bagaj Bilgileri";
            //
            // cmbBagajBilet
            //
            this.cmbBagajBilet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBagajBilet.FormattingEnabled = true;
            this.cmbBagajBilet.Location = new System.Drawing.Point(150, 36);
            this.cmbBagajBilet.Name = "cmbBagajBilet";
            this.cmbBagajBilet.Size = new System.Drawing.Size(226, 28);
            this.cmbBagajBilet.TabIndex = 0;
            //
            // lblBagajBilet
            //
            this.lblBagajBilet.AutoSize = true;
            this.lblBagajBilet.Location = new System.Drawing.Point(16, 41);
            this.lblBagajBilet.Name = "lblBagajBilet";
            this.lblBagajBilet.Text = "Bilet:";
            //
            // numBagajAgirlik
            //
            this.numBagajAgirlik.DecimalPlaces = 2;
            this.numBagajAgirlik.Maximum = 100;
            this.numBagajAgirlik.Value = 15;
            this.numBagajAgirlik.Location = new System.Drawing.Point(150, 80);
            this.numBagajAgirlik.Name = "numBagajAgirlik";
            this.numBagajAgirlik.Size = new System.Drawing.Size(226, 27);
            this.numBagajAgirlik.TabIndex = 1;
            //
            // lblBagajAgirlik
            //
            this.lblBagajAgirlik.AutoSize = true;
            this.lblBagajAgirlik.Location = new System.Drawing.Point(16, 85);
            this.lblBagajAgirlik.Name = "lblBagajAgirlik";
            this.lblBagajAgirlik.Text = "Ağırlık (kg):";
            //
            // cmbBagajTuru
            //
            this.cmbBagajTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBagajTuru.FormattingEnabled = true;
            this.cmbBagajTuru.Location = new System.Drawing.Point(150, 124);
            this.cmbBagajTuru.Name = "cmbBagajTuru";
            this.cmbBagajTuru.Size = new System.Drawing.Size(226, 28);
            this.cmbBagajTuru.TabIndex = 2;
            //
            // lblBagajTur
            //
            this.lblBagajTur.AutoSize = true;
            this.lblBagajTur.Location = new System.Drawing.Point(16, 129);
            this.lblBagajTur.Name = "lblBagajTur";
            this.lblBagajTur.Text = "Bagaj Türü:";
            //
            // numBagajUcret
            //
            this.numBagajUcret.DecimalPlaces = 2;
            this.numBagajUcret.Maximum = 100000;
            this.numBagajUcret.Location = new System.Drawing.Point(150, 168);
            this.numBagajUcret.Name = "numBagajUcret";
            this.numBagajUcret.Size = new System.Drawing.Size(226, 27);
            this.numBagajUcret.TabIndex = 3;
            //
            // lblBagajUcret
            //
            this.lblBagajUcret.AutoSize = true;
            this.lblBagajUcret.Location = new System.Drawing.Point(16, 173);
            this.lblBagajUcret.Name = "lblBagajUcret";
            this.lblBagajUcret.Text = "Ücret (TL):";
            //
            // btnBagajEkle
            //
            this.btnBagajEkle.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.btnBagajEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBagajEkle.FlatAppearance.BorderSize = 0;
            this.btnBagajEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBagajEkle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnBagajEkle.ForeColor = System.Drawing.Color.White;
            this.btnBagajEkle.Location = new System.Drawing.Point(16, 360);
            this.btnBagajEkle.Name = "btnBagajEkle";
            this.btnBagajEkle.Size = new System.Drawing.Size(174, 40);
            this.btnBagajEkle.TabIndex = 4;
            this.btnBagajEkle.Text = "Ekle";
            this.btnBagajEkle.UseVisualStyleBackColor = false;
            this.btnBagajEkle.Click += new System.EventHandler(this.btnBagajEkle_Click);
            //
            // btnBagajGuncelle
            //
            this.btnBagajGuncelle.BackColor = System.Drawing.Color.FromArgb(41, 128, 185);
            this.btnBagajGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBagajGuncelle.FlatAppearance.BorderSize = 0;
            this.btnBagajGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBagajGuncelle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnBagajGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnBagajGuncelle.Location = new System.Drawing.Point(204, 360);
            this.btnBagajGuncelle.Name = "btnBagajGuncelle";
            this.btnBagajGuncelle.Size = new System.Drawing.Size(174, 40);
            this.btnBagajGuncelle.TabIndex = 5;
            this.btnBagajGuncelle.Text = "Güncelle";
            this.btnBagajGuncelle.UseVisualStyleBackColor = false;
            this.btnBagajGuncelle.Click += new System.EventHandler(this.btnBagajGuncelle_Click);
            //
            // btnBagajSil
            //
            this.btnBagajSil.BackColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.btnBagajSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBagajSil.FlatAppearance.BorderSize = 0;
            this.btnBagajSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBagajSil.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnBagajSil.ForeColor = System.Drawing.Color.White;
            this.btnBagajSil.Location = new System.Drawing.Point(16, 412);
            this.btnBagajSil.Name = "btnBagajSil";
            this.btnBagajSil.Size = new System.Drawing.Size(174, 40);
            this.btnBagajSil.TabIndex = 6;
            this.btnBagajSil.Text = "Sil";
            this.btnBagajSil.UseVisualStyleBackColor = false;
            this.btnBagajSil.Click += new System.EventHandler(this.btnBagajSil_Click);
            //
            // btnBagajTemizle
            //
            this.btnBagajTemizle.BackColor = System.Drawing.Color.FromArgb(127, 140, 141);
            this.btnBagajTemizle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBagajTemizle.FlatAppearance.BorderSize = 0;
            this.btnBagajTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBagajTemizle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnBagajTemizle.ForeColor = System.Drawing.Color.White;
            this.btnBagajTemizle.Location = new System.Drawing.Point(204, 412);
            this.btnBagajTemizle.Name = "btnBagajTemizle";
            this.btnBagajTemizle.Size = new System.Drawing.Size(174, 40);
            this.btnBagajTemizle.TabIndex = 7;
            this.btnBagajTemizle.Text = "Temizle";
            this.btnBagajTemizle.UseVisualStyleBackColor = false;
            this.btnBagajTemizle.Click += new System.EventHandler(this.btnBagajTemizle_Click);
            //
            // lblBagajNot
            //
            this.lblBagajNot.AutoSize = true;
            this.lblBagajNot.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Italic);
            this.lblBagajNot.ForeColor = System.Drawing.Color.DimGray;
            this.lblBagajNot.Location = new System.Drawing.Point(16, 478);
            this.lblBagajNot.Name = "lblBagajNot";
            this.lblBagajNot.Text = "Güncelleme veya silme için listeden bir kayıt seçin.";
            //
            // tpRaporlar
            //
            this.tpRaporlar.Controls.Add(this.dgvRapor);
            this.tpRaporlar.Controls.Add(this.btnRaporDoluluk);
            this.tpRaporlar.Controls.Add(this.btnRaporYolcuOzet);
            this.tpRaporlar.Controls.Add(this.btnRaporEnPahali);
            this.tpRaporlar.Location = new System.Drawing.Point(4, 31);
            this.tpRaporlar.Name = "tpRaporlar";
            this.tpRaporlar.Size = new System.Drawing.Size(1248, 637);
            this.tpRaporlar.TabIndex = 7;
            this.tpRaporlar.Text = "Raporlar";
            this.tpRaporlar.UseVisualStyleBackColor = true;
            //
            // btnRaporEnPahali
            //
            this.btnRaporEnPahali.BackColor = System.Drawing.Color.FromArgb(41, 128, 185);
            this.btnRaporEnPahali.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRaporEnPahali.FlatAppearance.BorderSize = 0;
            this.btnRaporEnPahali.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRaporEnPahali.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRaporEnPahali.ForeColor = System.Drawing.Color.White;
            this.btnRaporEnPahali.Location = new System.Drawing.Point(16, 18);
            this.btnRaporEnPahali.Name = "btnRaporEnPahali";
            this.btnRaporEnPahali.Size = new System.Drawing.Size(230, 40);
            this.btnRaporEnPahali.TabIndex = 0;
            this.btnRaporEnPahali.Text = "En Pahalı 5 Uçuş";
            this.btnRaporEnPahali.UseVisualStyleBackColor = false;
            this.btnRaporEnPahali.Click += new System.EventHandler(this.btnRaporEnPahali_Click);
            //
            // btnRaporYolcuOzet
            //
            this.btnRaporYolcuOzet.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.btnRaporYolcuOzet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRaporYolcuOzet.FlatAppearance.BorderSize = 0;
            this.btnRaporYolcuOzet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRaporYolcuOzet.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRaporYolcuOzet.ForeColor = System.Drawing.Color.White;
            this.btnRaporYolcuOzet.Location = new System.Drawing.Point(258, 18);
            this.btnRaporYolcuOzet.Name = "btnRaporYolcuOzet";
            this.btnRaporYolcuOzet.Size = new System.Drawing.Size(230, 40);
            this.btnRaporYolcuOzet.TabIndex = 1;
            this.btnRaporYolcuOzet.Text = "Yolcu Rezervasyon Özeti";
            this.btnRaporYolcuOzet.UseVisualStyleBackColor = false;
            this.btnRaporYolcuOzet.Click += new System.EventHandler(this.btnRaporYolcuOzet_Click);
            //
            // btnRaporDoluluk
            //
            this.btnRaporDoluluk.BackColor = System.Drawing.Color.FromArgb(142, 68, 173);
            this.btnRaporDoluluk.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRaporDoluluk.FlatAppearance.BorderSize = 0;
            this.btnRaporDoluluk.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRaporDoluluk.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRaporDoluluk.ForeColor = System.Drawing.Color.White;
            this.btnRaporDoluluk.Location = new System.Drawing.Point(500, 18);
            this.btnRaporDoluluk.Name = "btnRaporDoluluk";
            this.btnRaporDoluluk.Size = new System.Drawing.Size(230, 40);
            this.btnRaporDoluluk.TabIndex = 2;
            this.btnRaporDoluluk.Text = "Uçuş Doluluk Oranları";
            this.btnRaporDoluluk.UseVisualStyleBackColor = false;
            this.btnRaporDoluluk.Click += new System.EventHandler(this.btnRaporDoluluk_Click);
            //
            // dgvRapor
            //
            this.dgvRapor.AllowUserToAddRows = false;
            this.dgvRapor.AllowUserToDeleteRows = false;
            this.dgvRapor.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRapor.BackgroundColor = System.Drawing.Color.White;
            this.dgvRapor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvRapor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvRapor.Location = new System.Drawing.Point(14, 74);
            this.dgvRapor.MultiSelect = false;
            this.dgvRapor.Name = "dgvRapor";
            this.dgvRapor.ReadOnly = true;
            this.dgvRapor.RowHeadersVisible = false;
            this.dgvRapor.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRapor.Size = new System.Drawing.Size(1222, 540);
            this.dgvRapor.TabIndex = 3;
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1280, 760);
            this.Controls.Add(this.tabAna);
            this.Controls.Add(this.panelUst);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Betül Hava Yolları Otomasyonu";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.panelUst.ResumeLayout(false);
            this.panelUst.PerformLayout();
            this.tabAna.ResumeLayout(false);
            this.tpUcuslar.ResumeLayout(false);
            this.grpUcus.ResumeLayout(false);
            this.grpUcus.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUcus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUcusFiyat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUcusKoltuk)).EndInit();
            this.tpHavalimanlari.ResumeLayout(false);
            this.grpHavalimani.ResumeLayout(false);
            this.grpHavalimani.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHavalimani)).EndInit();
            this.tpYolcular.ResumeLayout(false);
            this.grpYolcu.ResumeLayout(false);
            this.grpYolcu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvYolcu)).EndInit();
            this.tpRezervasyonlar.ResumeLayout(false);
            this.grpRezervasyon.ResumeLayout(false);
            this.grpRezervasyon.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRezervasyon)).EndInit();
            this.tpBiletler.ResumeLayout(false);
            this.grpBilet.ResumeLayout(false);
            this.grpBilet.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBilet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBiletFiyat)).EndInit();
            this.tpOdemeler.ResumeLayout(false);
            this.grpOdeme.ResumeLayout(false);
            this.grpOdeme.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOdeme)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numOdemeTutar)).EndInit();
            this.tpBagajlar.ResumeLayout(false);
            this.grpBagaj.ResumeLayout(false);
            this.grpBagaj.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBagaj)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBagajAgirlik)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBagajUcret)).EndInit();
            this.tpRaporlar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRapor)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelUst;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.TabControl tabAna;
        private System.Windows.Forms.TabPage tpUcuslar;
        private System.Windows.Forms.DataGridView dgvUcus;
        private System.Windows.Forms.GroupBox grpUcus;
        private System.Windows.Forms.TextBox txtUcusKodu;
        private System.Windows.Forms.Label lblUcusKodu;
        private System.Windows.Forms.ComboBox cmbUcusKalkis;
        private System.Windows.Forms.Label lblUcusKalkis;
        private System.Windows.Forms.ComboBox cmbUcusVaris;
        private System.Windows.Forms.Label lblUcusVaris;
        private System.Windows.Forms.DateTimePicker dtpUcusKalkis;
        private System.Windows.Forms.Label lblUcusKalkisZaman;
        private System.Windows.Forms.DateTimePicker dtpUcusVaris;
        private System.Windows.Forms.Label lblUcusVarisZaman;
        private System.Windows.Forms.NumericUpDown numUcusFiyat;
        private System.Windows.Forms.Label lblUcusFiyat;
        private System.Windows.Forms.NumericUpDown numUcusKoltuk;
        private System.Windows.Forms.Label lblUcusKoltuk;
        private System.Windows.Forms.Button btnUcusEkle;
        private System.Windows.Forms.Button btnUcusGuncelle;
        private System.Windows.Forms.Button btnUcusSil;
        private System.Windows.Forms.Button btnUcusTemizle;
        private System.Windows.Forms.Label lblUcusNot;
        private System.Windows.Forms.TabPage tpHavalimanlari;
        private System.Windows.Forms.DataGridView dgvHavalimani;
        private System.Windows.Forms.GroupBox grpHavalimani;
        private System.Windows.Forms.TextBox txtHavKod;
        private System.Windows.Forms.Label lblHavKod;
        private System.Windows.Forms.TextBox txtHavAd;
        private System.Windows.Forms.Label lblHavAd;
        private System.Windows.Forms.TextBox txtHavSehir;
        private System.Windows.Forms.Label lblHavSehir;
        private System.Windows.Forms.Button btnHavEkle;
        private System.Windows.Forms.Button btnHavGuncelle;
        private System.Windows.Forms.Button btnHavSil;
        private System.Windows.Forms.Button btnHavTemizle;
        private System.Windows.Forms.Label lblHavNot;
        private System.Windows.Forms.TabPage tpYolcular;
        private System.Windows.Forms.DataGridView dgvYolcu;
        private System.Windows.Forms.GroupBox grpYolcu;
        private System.Windows.Forms.TextBox txtYolcuTc;
        private System.Windows.Forms.Label lblYolcuTc;
        private System.Windows.Forms.TextBox txtYolcuAd;
        private System.Windows.Forms.Label lblYolcuAd;
        private System.Windows.Forms.TextBox txtYolcuSoyad;
        private System.Windows.Forms.Label lblYolcuSoyad;
        private System.Windows.Forms.DateTimePicker dtpYolcuDogum;
        private System.Windows.Forms.Label lblYolcuDogum;
        private System.Windows.Forms.ComboBox cmbYolcuCinsiyet;
        private System.Windows.Forms.Label lblYolcuCinsiyet;
        private System.Windows.Forms.TextBox txtYolcuTelefon;
        private System.Windows.Forms.Label lblYolcuTelefon;
        private System.Windows.Forms.TextBox txtYolcuEmail;
        private System.Windows.Forms.Label lblYolcuEmail;
        private System.Windows.Forms.Button btnYolcuEkle;
        private System.Windows.Forms.Button btnYolcuGuncelle;
        private System.Windows.Forms.Button btnYolcuSil;
        private System.Windows.Forms.Button btnYolcuTemizle;
        private System.Windows.Forms.Label lblYolcuNot;
        private System.Windows.Forms.TabPage tpRezervasyonlar;
        private System.Windows.Forms.DataGridView dgvRezervasyon;
        private System.Windows.Forms.GroupBox grpRezervasyon;
        private System.Windows.Forms.TextBox txtRezervasyonPnr;
        private System.Windows.Forms.Label lblRezPnr;
        private System.Windows.Forms.ComboBox cmbRezervasyonYolcu;
        private System.Windows.Forms.Label lblRezYolcu;
        private System.Windows.Forms.ComboBox cmbRezervasyonUcus;
        private System.Windows.Forms.Label lblRezUcus;
        private System.Windows.Forms.ComboBox cmbRezervasyonDurum;
        private System.Windows.Forms.Label lblRezDurum;
        private System.Windows.Forms.Button btnRezEkle;
        private System.Windows.Forms.Button btnRezGuncelle;
        private System.Windows.Forms.Button btnRezSil;
        private System.Windows.Forms.Button btnRezTemizle;
        private System.Windows.Forms.Label lblRezNot;
        private System.Windows.Forms.TabPage tpBiletler;
        private System.Windows.Forms.DataGridView dgvBilet;
        private System.Windows.Forms.GroupBox grpBilet;
        private System.Windows.Forms.ComboBox cmbBiletRezervasyon;
        private System.Windows.Forms.Label lblBiletRez;
        private System.Windows.Forms.TextBox txtBiletKoltuk;
        private System.Windows.Forms.Label lblBiletKoltuk;
        private System.Windows.Forms.ComboBox cmbBiletSinif;
        private System.Windows.Forms.Label lblBiletSinif;
        private System.Windows.Forms.NumericUpDown numBiletFiyat;
        private System.Windows.Forms.Label lblBiletFiyat;
        private System.Windows.Forms.Button btnBiletEkle;
        private System.Windows.Forms.Button btnBiletGuncelle;
        private System.Windows.Forms.Button btnBiletSil;
        private System.Windows.Forms.Button btnBiletTemizle;
        private System.Windows.Forms.Label lblBiletNot;
        private System.Windows.Forms.TabPage tpOdemeler;
        private System.Windows.Forms.DataGridView dgvOdeme;
        private System.Windows.Forms.GroupBox grpOdeme;
        private System.Windows.Forms.ComboBox cmbOdemeBilet;
        private System.Windows.Forms.Label lblOdemeBilet;
        private System.Windows.Forms.NumericUpDown numOdemeTutar;
        private System.Windows.Forms.Label lblOdemeTutar;
        private System.Windows.Forms.ComboBox cmbOdemeTuru;
        private System.Windows.Forms.Label lblOdemeTur;
        private System.Windows.Forms.Button btnOdemeEkle;
        private System.Windows.Forms.Button btnOdemeGuncelle;
        private System.Windows.Forms.Button btnOdemeSil;
        private System.Windows.Forms.Button btnOdemeTemizle;
        private System.Windows.Forms.Label lblOdemeNot;
        private System.Windows.Forms.TabPage tpBagajlar;
        private System.Windows.Forms.DataGridView dgvBagaj;
        private System.Windows.Forms.GroupBox grpBagaj;
        private System.Windows.Forms.ComboBox cmbBagajBilet;
        private System.Windows.Forms.Label lblBagajBilet;
        private System.Windows.Forms.NumericUpDown numBagajAgirlik;
        private System.Windows.Forms.Label lblBagajAgirlik;
        private System.Windows.Forms.ComboBox cmbBagajTuru;
        private System.Windows.Forms.Label lblBagajTur;
        private System.Windows.Forms.NumericUpDown numBagajUcret;
        private System.Windows.Forms.Label lblBagajUcret;
        private System.Windows.Forms.Button btnBagajEkle;
        private System.Windows.Forms.Button btnBagajGuncelle;
        private System.Windows.Forms.Button btnBagajSil;
        private System.Windows.Forms.Button btnBagajTemizle;
        private System.Windows.Forms.Label lblBagajNot;
        private System.Windows.Forms.TabPage tpRaporlar;
        private System.Windows.Forms.DataGridView dgvRapor;
        private System.Windows.Forms.Button btnRaporEnPahali;
        private System.Windows.Forms.Button btnRaporYolcuOzet;
        private System.Windows.Forms.Button btnRaporDoluluk;
    }
}
