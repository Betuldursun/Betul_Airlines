using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace BetulHavaYollariOtomasyonu
{
    public partial class MainForm : Form
    {
        private string baglantiCumlesi = ConfigurationManager.ConnectionStrings["BetulHavaYollariDBConnectionString"].ConnectionString;
        private int seciliUcusId = 0;
        private int seciliHavalimaniId = 0;
        private int seciliYolcuId = 0;
        private int seciliRezervasyonId = 0;
        private int seciliBiletId = 0;
        private int seciliOdemeId = 0;
        private int seciliBagajId = 0;
        private Random rastgele = new Random();
        public bool CikisYapildi { get; private set; }

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            TemaAyarla();
            ComboAyarlariniYap();
            CombolariYukle();
            TemizleHavalimani();
            TemizleUcus();
            TemizleYolcu();
            TemizleRezervasyon();
            TemizleBilet();
            TemizleOdeme();
            TemizleBagaj();
        }

        private void TemaAyarla()
        {
            DataGridView[] gridler = { dgvUcus, dgvHavalimani, dgvYolcu, dgvRezervasyon, dgvBilet, dgvOdeme, dgvBagaj };

            foreach (DataGridView grid in gridler)
            {
                grid.BorderStyle = BorderStyle.FixedSingle;
                grid.BackgroundColor = Color.White;
                grid.EnableHeadersVisualStyles = false;
                grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(9, 107, 110);
                grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(9, 107, 110);
                grid.ColumnHeadersHeight = 32;
                grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
                grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(198, 237, 234);
                grid.DefaultCellStyle.SelectionForeColor = Color.Black;
                grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 250, 249);
                grid.RowTemplate.Height = 27;
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
                grid.AllowUserToResizeRows = false;
            }

            Label[] bilgiler = { lblUcusBilgi, lblHavBilgi, lblYolcuBilgi, lblRezBilgi, lblBiletBilgi, lblOdemeBilgi, lblBagajBilgi };

            foreach (Label bilgi in bilgiler)
            {
                bilgi.BringToFront();
            }

            GroupBox[] gruplar = { grpUcus, grpHavalimani, grpYolcu, grpRezervasyon, grpBilet, grpOdeme, grpBagaj };

            foreach (GroupBox grup in gruplar)
            {
                grup.BackColor = Color.FromArgb(228, 247, 245);
                grup.ForeColor = Color.FromArgb(5, 59, 64);
            }

            try
            {
                string klasor = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                picUcak1.Image = Image.FromFile(Path.Combine(klasor, "Resources", "ucak_1.png"));
                picUcak2.Image = Image.FromFile(Path.Combine(klasor, "Resources", "ucak_1.png"));
                picUcak3.Image = Image.FromFile(Path.Combine(klasor, "Resources", "ucak_1.png"));
            }
            catch
            {
            }
        }

        private void ComboAyarlariniYap()
        {
            cmbYolcuCinsiyet.Items.Add("Erkek");
            cmbYolcuCinsiyet.Items.Add("Kadın");

            cmbRezervasyonDurum.Items.Add("Aktif");
            cmbRezervasyonDurum.Items.Add("Iptal");

            cmbBiletSinif.Items.Add("Ekonomi");
            cmbBiletSinif.Items.Add("Business");

            cmbOdemeTuru.Items.Add("KrediKarti");
            cmbOdemeTuru.Items.Add("Nakit");
            cmbOdemeTuru.Items.Add("Havale");

            cmbBagajTuru.Items.Add("Kabin Bagajı");
            cmbBagajTuru.Items.Add("Kayıtlı Bagaj");

            cmbUcusKalkis.DisplayMember = "Gosterim";
            cmbUcusKalkis.ValueMember = "havalimani_id";
            cmbUcusVaris.DisplayMember = "Gosterim";
            cmbUcusVaris.ValueMember = "havalimani_id";

            cmbRezervasyonYolcu.DisplayMember = "Gosterim";
            cmbRezervasyonYolcu.ValueMember = "yolcu_id";
            cmbRezervasyonUcus.DisplayMember = "Gosterim";
            cmbRezervasyonUcus.ValueMember = "ucus_id";

            cmbBiletRezervasyon.DisplayMember = "Gosterim";
            cmbBiletRezervasyon.ValueMember = "rezervasyon_id";

            cmbOdemeBilet.DisplayMember = "Gosterim";
            cmbOdemeBilet.ValueMember = "bilet_id";

            cmbBagajBilet.DisplayMember = "Gosterim";
            cmbBagajBilet.ValueMember = "bilet_id";
        }

        private void GosterimEkle(DataTable tablo, params string[] kolonlar)
        {
            tablo.Columns.Add("Gosterim", typeof(string));

            foreach (DataRow satir in tablo.Rows)
            {
                string[] parcalar = new string[kolonlar.Length];

                for (int i = 0; i < kolonlar.Length; i++)
                {
                    object deger = satir[kolonlar[i]];

                    if (deger is DateTime)
                    {
                        parcalar[i] = ((DateTime)deger).ToString("dd.MM.yyyy HH:mm");
                    }
                    else
                    {
                        parcalar[i] = Convert.ToString(deger);
                    }
                }

                satir["Gosterim"] = string.Join(" | ", parcalar);
            }
        }

        private void KolonGizle(DataGridView grid, params string[] kolonlar)
        {
            foreach (string kolon in kolonlar)
            {
                if (grid.Columns.Contains(kolon))
                {
                    grid.Columns[kolon].Visible = false;
                }
            }
        }

        private void CombolariYukle()
        {
            HavalimaniComboDoldur();
            UcusComboDoldur();
            YolcuComboDoldur();
            RezervasyonComboDoldur();
            BiletComboDoldur();
        }

        private void btnHavListele_Click(object sender, EventArgs e)
        {
            HavalimaniYukle();
            TemizleHavalimani();
        }

        private void HavalimaniYukle()
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                using (SqlCommand komut = new SqlCommand("sp_Havalimani_Select", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adaptor = new SqlDataAdapter(komut);
                    DataTable tablo = new DataTable();
                    adaptor.Fill(tablo);
                    dgvHavalimani.DataSource = tablo;
                }

                KolonGizle(dgvHavalimani, "havalimani_id");
                lblHavBilgi.Visible = false;
                HavalimaniComboDoldur();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Havalimanları listelenirken hata oluştu: " + ex.Message);
            }
        }

        private void HavalimaniComboDoldur()
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                using (SqlCommand komut = new SqlCommand("sp_Havalimani_Select", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adaptor = new SqlDataAdapter(komut);
                    DataTable tablo = new DataTable();
                    adaptor.Fill(tablo);
                    GosterimEkle(tablo, "kod", "ad", "sehir");
                    cmbUcusKalkis.DataSource = tablo;
                    cmbUcusKalkis.SelectedIndex = -1;
                    cmbUcusVaris.DataSource = tablo.Copy();
                    cmbUcusVaris.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Havalimanı listesi yüklenirken hata oluştu: " + ex.Message);
            }
        }

        private void TemizleHavalimani()
        {
            txtHavKod.Clear();
            txtHavAd.Clear();
            txtHavSehir.Clear();
            seciliHavalimaniId = 0;
            dgvHavalimani.ClearSelection();
        }

        private void dgvHavalimani_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            seciliHavalimaniId = Convert.ToInt32(dgvHavalimani.Rows[e.RowIndex].Cells["havalimani_id"].Value);
        }

        private void HavalimaniSatiriniAktar(DataGridViewRow satir)
        {
            seciliHavalimaniId = Convert.ToInt32(satir.Cells["havalimani_id"].Value);
            txtHavKod.Text = satir.Cells["kod"].Value.ToString();
            txtHavAd.Text = satir.Cells["ad"].Value.ToString();
            txtHavSehir.Text = satir.Cells["sehir"].Value.ToString();
        }

        private void btnHavEkle_Click(object sender, EventArgs e)
        {
            if (txtHavKod.Text.Trim() == "" || txtHavAd.Text.Trim() == "" || txtHavSehir.Text.Trim() == "")
            {
                MessageBox.Show("Kod, ad ve şehir alanlarını doldurun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                using (SqlCommand komut = new SqlCommand("sp_Havalimani_Insert", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    komut.Parameters.AddWithValue("@kod", txtHavKod.Text.Trim());
                    komut.Parameters.AddWithValue("@ad", txtHavAd.Text.Trim());
                    komut.Parameters.AddWithValue("@sehir", txtHavSehir.Text.Trim());
                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Havalimanı eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                HavalimaniYukle();
                TemizleHavalimani();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme sırasında hata oluştu: " + ex.Message);
            }
        }

        private void btnHavGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliHavalimaniId == 0)
            {
                MessageBox.Show("Güncellemek için listeden bir havalimanı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtHavKod.Text.Trim() == "" || txtHavAd.Text.Trim() == "" || txtHavSehir.Text.Trim() == "")
            {
                MessageBox.Show("Kod, ad ve şehir alanlarını doldurun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                using (SqlCommand komut = new SqlCommand("sp_Havalimani_Update", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    komut.Parameters.AddWithValue("@havalimani_id", seciliHavalimaniId);
                    komut.Parameters.AddWithValue("@kod", txtHavKod.Text.Trim());
                    komut.Parameters.AddWithValue("@ad", txtHavAd.Text.Trim());
                    komut.Parameters.AddWithValue("@sehir", txtHavSehir.Text.Trim());
                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Havalimanı güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                HavalimaniYukle();
                TemizleHavalimani();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme sırasında hata oluştu: " + ex.Message);
            }
        }

        private void btnHavSil_Click(object sender, EventArgs e)
        {
            if (seciliHavalimaniId == 0)
            {
                MessageBox.Show("Silmek için listeden bir havalimanı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Seçili havalimanı silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                using (SqlCommand komut = new SqlCommand("sp_Havalimani_Delete", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    komut.Parameters.AddWithValue("@havalimani_id", seciliHavalimaniId);
                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Havalimanı silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                HavalimaniYukle();
                TemizleHavalimani();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme sırasında hata oluştu: " + ex.Message);
            }
        }

        private void btnHavGuncellemeBaslat_Click(object sender, EventArgs e)
        {
            if (dgvHavalimani.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellemek için bir havalimanı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            HavalimaniSatiriniAktar(dgvHavalimani.SelectedRows[0]);
        }

        private void btnUcusListele_Click(object sender, EventArgs e)
        {
            UcusYukle();
            TemizleUcus();
        }

        private void UcusYukle()
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                using (SqlCommand komut = new SqlCommand("sp_Ucus_Select", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adaptor = new SqlDataAdapter(komut);
                    DataTable tablo = new DataTable();
                    adaptor.Fill(tablo);
                    dgvUcus.DataSource = tablo;
                }

                KolonGizle(dgvUcus, "ucus_id", "kalkis_havalimani_id", "varis_havalimani_id", "kalkis_kod", "kalkis_sehir", "varis_kod", "varis_sehir");
                lblUcusBilgi.Visible = false;
                UcusComboDoldur();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Uçuşlar listelenirken hata oluştu: " + ex.Message);
            }
        }

        private void UcusComboDoldur()
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                using (SqlCommand komut = new SqlCommand("sp_Ucus_Select", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adaptor = new SqlDataAdapter(komut);
                    DataTable tablo = new DataTable();
                    adaptor.Fill(tablo);
                    GosterimEkle(tablo, "ucus_kodu", "rota", "kalkis_zamani");
                    cmbRezervasyonUcus.DataSource = tablo;
                    cmbRezervasyonUcus.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Uçuş listesi yüklenirken hata oluştu: " + ex.Message);
            }
        }

        private void TemizleUcus()
        {
            txtUcusKodu.Text = "BH";
            cmbUcusKalkis.SelectedIndex = -1;
            cmbUcusVaris.SelectedIndex = -1;
            dtpUcusKalkis.Value = DateTime.Today.AddDays(1).AddHours(8);
            dtpUcusVaris.Value = DateTime.Today.AddDays(1).AddHours(10);
            numUcusFiyat.Value = 0;
            numUcusKoltuk.Value = 180;
            seciliUcusId = 0;
            dgvUcus.ClearSelection();
        }

        private void dgvUcus_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            seciliUcusId = Convert.ToInt32(dgvUcus.Rows[e.RowIndex].Cells["ucus_id"].Value);
        }

        private void UcusSatiriniAktar(DataGridViewRow satir)
        {
            seciliUcusId = Convert.ToInt32(satir.Cells["ucus_id"].Value);
            txtUcusKodu.Text = satir.Cells["ucus_kodu"].Value.ToString();
            cmbUcusKalkis.SelectedValue = satir.Cells["kalkis_havalimani_id"].Value;
            cmbUcusVaris.SelectedValue = satir.Cells["varis_havalimani_id"].Value;
            dtpUcusKalkis.Value = Convert.ToDateTime(satir.Cells["kalkis_zamani"].Value);
            dtpUcusVaris.Value = Convert.ToDateTime(satir.Cells["varis_zamani"].Value);
            numUcusFiyat.Value = Convert.ToDecimal(satir.Cells["temel_fiyat"].Value);
            numUcusKoltuk.Value = Convert.ToDecimal(satir.Cells["toplam_koltuk"].Value);
        }

        private bool UcusKontrol()
        {
            string kod = txtUcusKodu.Text.Trim().ToUpper();
            int sayi = 0;

            if (kod.Length != 6 || !kod.StartsWith("BH"))
            {
                MessageBox.Show("Uçuş kodu BH ile başlamalı ve 6 karakter olmalıdır. Örnek: BH2100", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(kod.Substring(2), out sayi))
            {
                MessageBox.Show("Uçuş kodunun son 4 karakteri rakam olmalıdır. Örnek: BH2100", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbUcusKalkis.SelectedValue == null || cmbUcusVaris.SelectedValue == null)
            {
                MessageBox.Show("Kalkış ve varış havalimanı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbUcusKalkis.SelectedValue.ToString() == cmbUcusVaris.SelectedValue.ToString())
            {
                MessageBox.Show("Kalkış ve varış havalimanı aynı olamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (dtpUcusVaris.Value <= dtpUcusKalkis.Value)
            {
                MessageBox.Show("Varış zamanı kalkış zamanından sonra olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (numUcusFiyat.Value <= 0)
            {
                MessageBox.Show("Temel fiyat sıfırdan büyük olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (numUcusKoltuk.Value <= 0)
            {
                MessageBox.Show("Toplam koltuk sıfırdan büyük olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnUcusEkle_Click(object sender, EventArgs e)
        {
            if (!UcusKontrol())
            {
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                using (SqlCommand komut = new SqlCommand("sp_Ucus_Insert", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    komut.Parameters.AddWithValue("@ucus_kodu", txtUcusKodu.Text.Trim().ToUpper());
                    komut.Parameters.AddWithValue("@kalkis_havalimani_id", cmbUcusKalkis.SelectedValue);
                    komut.Parameters.AddWithValue("@varis_havalimani_id", cmbUcusVaris.SelectedValue);
                    komut.Parameters.AddWithValue("@kalkis_zamani", dtpUcusKalkis.Value);
                    komut.Parameters.AddWithValue("@varis_zamani", dtpUcusVaris.Value);
                    komut.Parameters.AddWithValue("@temel_fiyat", numUcusFiyat.Value);
                    komut.Parameters.AddWithValue("@toplam_koltuk", Convert.ToInt16(numUcusKoltuk.Value));
                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Uçuş eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                UcusYukle();
                TemizleUcus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme sırasında hata oluştu: " + ex.Message);
            }
        }

        private void btnUcusGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliUcusId == 0)
            {
                MessageBox.Show("Güncellemek için listeden bir uçuş seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!UcusKontrol())
            {
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                using (SqlCommand komut = new SqlCommand("sp_Ucus_Update", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    komut.Parameters.AddWithValue("@ucus_id", seciliUcusId);
                    komut.Parameters.AddWithValue("@ucus_kodu", txtUcusKodu.Text.Trim().ToUpper());
                    komut.Parameters.AddWithValue("@kalkis_havalimani_id", cmbUcusKalkis.SelectedValue);
                    komut.Parameters.AddWithValue("@varis_havalimani_id", cmbUcusVaris.SelectedValue);
                    komut.Parameters.AddWithValue("@kalkis_zamani", dtpUcusKalkis.Value);
                    komut.Parameters.AddWithValue("@varis_zamani", dtpUcusVaris.Value);
                    komut.Parameters.AddWithValue("@temel_fiyat", numUcusFiyat.Value);
                    komut.Parameters.AddWithValue("@toplam_koltuk", Convert.ToInt16(numUcusKoltuk.Value));
                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Uçuş güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                UcusYukle();
                TemizleUcus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme sırasında hata oluştu: " + ex.Message);
            }
        }

        private void btnUcusSil_Click(object sender, EventArgs e)
        {
            if (seciliUcusId == 0)
            {
                MessageBox.Show("Silmek için listeden bir uçuş seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Seçili uçuş silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                using (SqlCommand komut = new SqlCommand("sp_Ucus_Delete", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    komut.Parameters.AddWithValue("@ucus_id", seciliUcusId);
                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Uçuş silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                UcusYukle();
                TemizleUcus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme sırasında hata oluştu: " + ex.Message);
            }
        }

        private void btnUcusGuncellemeBaslat_Click(object sender, EventArgs e)
        {
            if (dgvUcus.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellemek için bir uçuş seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            UcusSatiriniAktar(dgvUcus.SelectedRows[0]);
        }

        private void btnYolcuListele_Click(object sender, EventArgs e)
        {
            YolcuYukle();
            TemizleYolcu();
        }

        private void YolcuYukle()
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                using (SqlCommand komut = new SqlCommand("sp_Yolcu_Select", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adaptor = new SqlDataAdapter(komut);
                    DataTable tablo = new DataTable();
                    adaptor.Fill(tablo);
                    dgvYolcu.DataSource = tablo;
                }

                KolonGizle(dgvYolcu, "yolcu_id", "ad_soyad");
                lblYolcuBilgi.Visible = false;
                YolcuComboDoldur();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Yolcular listelenirken hata oluştu: " + ex.Message);
            }
        }

        private void YolcuComboDoldur()
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                using (SqlCommand komut = new SqlCommand("sp_Yolcu_Select", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adaptor = new SqlDataAdapter(komut);
                    DataTable tablo = new DataTable();
                    adaptor.Fill(tablo);
                    GosterimEkle(tablo, "ad_soyad", "tc");
                    cmbRezervasyonYolcu.DataSource = tablo;
                    cmbRezervasyonYolcu.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Yolcu listesi yüklenirken hata oluştu: " + ex.Message);
            }
        }

        private void TemizleYolcu()
        {
            txtYolcuTc.Clear();
            txtYolcuAd.Clear();
            txtYolcuSoyad.Clear();
            dtpYolcuDogum.Value = DateTime.Today.AddYears(-30);
            cmbYolcuCinsiyet.SelectedIndex = -1;
            txtYolcuTelefon.Clear();
            txtYolcuEmail.Clear();
            seciliYolcuId = 0;
            dgvYolcu.ClearSelection();
        }

        private void dgvYolcu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            seciliYolcuId = Convert.ToInt32(dgvYolcu.Rows[e.RowIndex].Cells["yolcu_id"].Value);
        }

        private void YolcuSatiriniAktar(DataGridViewRow satir)
        {
            seciliYolcuId = Convert.ToInt32(satir.Cells["yolcu_id"].Value);
            txtYolcuTc.Text = satir.Cells["tc"].Value.ToString();
            txtYolcuAd.Text = satir.Cells["ad"].Value.ToString();
            txtYolcuSoyad.Text = satir.Cells["soyad"].Value.ToString();
            dtpYolcuDogum.Value = Convert.ToDateTime(satir.Cells["dogum_tarihi"].Value);
            cmbYolcuCinsiyet.SelectedItem = satir.Cells["cinsiyet"].Value.ToString();
            txtYolcuTelefon.Text = satir.Cells["telefon"].Value.ToString();
            txtYolcuEmail.Text = satir.Cells["email"].Value == DBNull.Value ? "" : satir.Cells["email"].Value.ToString();
        }

        private bool YolcuKontrol()
        {
            long sayi = 0;

            if (txtYolcuTc.Text.Trim().Length != 11 || !long.TryParse(txtYolcuTc.Text.Trim(), out sayi))
            {
                MessageBox.Show("T.C. kimlik numarası 11 haneli olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (txtYolcuAd.Text.Trim() == "" || txtYolcuSoyad.Text.Trim() == "")
            {
                MessageBox.Show("Ad ve soyad alanlarını doldurun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbYolcuCinsiyet.SelectedItem == null)
            {
                MessageBox.Show("Cinsiyet seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (txtYolcuTelefon.Text.Trim() == "")
            {
                MessageBox.Show("Telefon alanını doldurun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnYolcuEkle_Click(object sender, EventArgs e)
        {
            if (!YolcuKontrol())
            {
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                using (SqlCommand komut = new SqlCommand("sp_Yolcu_Insert", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    komut.Parameters.AddWithValue("@tc", txtYolcuTc.Text.Trim());
                    komut.Parameters.AddWithValue("@ad", txtYolcuAd.Text.Trim());
                    komut.Parameters.AddWithValue("@soyad", txtYolcuSoyad.Text.Trim());
                    komut.Parameters.AddWithValue("@dogum_tarihi", dtpYolcuDogum.Value.Date);
                    komut.Parameters.AddWithValue("@cinsiyet", cmbYolcuCinsiyet.SelectedItem.ToString());
                    komut.Parameters.AddWithValue("@telefon", txtYolcuTelefon.Text.Trim());

                    if (txtYolcuEmail.Text.Trim() == "")
                    {
                        komut.Parameters.AddWithValue("@email", DBNull.Value);
                    }
                    else
                    {
                        komut.Parameters.AddWithValue("@email", txtYolcuEmail.Text.Trim());
                    }

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Yolcu eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                YolcuYukle();
                TemizleYolcu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme sırasında hata oluştu: " + ex.Message);
            }
        }

        private void btnYolcuGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliYolcuId == 0)
            {
                MessageBox.Show("Güncellemek için listeden bir yolcu seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!YolcuKontrol())
            {
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                using (SqlCommand komut = new SqlCommand("sp_Yolcu_Update", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    komut.Parameters.AddWithValue("@yolcu_id", seciliYolcuId);
                    komut.Parameters.AddWithValue("@tc", txtYolcuTc.Text.Trim());
                    komut.Parameters.AddWithValue("@ad", txtYolcuAd.Text.Trim());
                    komut.Parameters.AddWithValue("@soyad", txtYolcuSoyad.Text.Trim());
                    komut.Parameters.AddWithValue("@dogum_tarihi", dtpYolcuDogum.Value.Date);
                    komut.Parameters.AddWithValue("@cinsiyet", cmbYolcuCinsiyet.SelectedItem.ToString());
                    komut.Parameters.AddWithValue("@telefon", txtYolcuTelefon.Text.Trim());

                    if (txtYolcuEmail.Text.Trim() == "")
                    {
                        komut.Parameters.AddWithValue("@email", DBNull.Value);
                    }
                    else
                    {
                        komut.Parameters.AddWithValue("@email", txtYolcuEmail.Text.Trim());
                    }

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Yolcu güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                YolcuYukle();
                TemizleYolcu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme sırasında hata oluştu: " + ex.Message);
            }
        }

        private void btnYolcuSil_Click(object sender, EventArgs e)
        {
            if (seciliYolcuId == 0)
            {
                MessageBox.Show("Silmek için listeden bir yolcu seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Seçili yolcu silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                using (SqlCommand komut = new SqlCommand("sp_Yolcu_Delete", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    komut.Parameters.AddWithValue("@yolcu_id", seciliYolcuId);
                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Yolcu silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                YolcuYukle();
                TemizleYolcu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme sırasında hata oluştu: " + ex.Message);
            }
        }

        private void btnYolcuGuncellemeBaslat_Click(object sender, EventArgs e)
        {
            if (dgvYolcu.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellemek için bir yolcu seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            YolcuSatiriniAktar(dgvYolcu.SelectedRows[0]);
        }

        private void btnRezListele_Click(object sender, EventArgs e)
        {
            RezervasyonYukle();
            TemizleRezervasyon();
        }

        private void RezervasyonYukle()
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                using (SqlCommand komut = new SqlCommand("sp_Rezervasyon_Select", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adaptor = new SqlDataAdapter(komut);
                    DataTable tablo = new DataTable();
                    adaptor.Fill(tablo);
                    dgvRezervasyon.DataSource = tablo;
                }

                KolonGizle(dgvRezervasyon, "rezervasyon_id", "yolcu_id", "ucus_id");
                lblRezBilgi.Visible = false;
                RezervasyonComboDoldur();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rezervasyonlar listelenirken hata oluştu: " + ex.Message);
            }
        }

        private void RezervasyonComboDoldur()
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                using (SqlCommand komut = new SqlCommand("sp_Rezervasyon_Select", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adaptor = new SqlDataAdapter(komut);
                    DataTable tablo = new DataTable();
                    adaptor.Fill(tablo);
                    GosterimEkle(tablo, "pnr", "yolcu", "durum");
                    cmbBiletRezervasyon.DataSource = tablo;
                    cmbBiletRezervasyon.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rezervasyon listesi yüklenirken hata oluştu: " + ex.Message);
            }
        }

        private string PnrUret()
        {
            string harfler = "ABCDEFGHJKLMNPRSTUVWXYZ";
            string rakamlar = "0123456789";
            string pnr = "";

            for (int i = 0; i < 3; i++)
            {
                pnr += harfler[rastgele.Next(harfler.Length)];
            }

            for (int i = 0; i < 3; i++)
            {
                pnr += rakamlar[rastgele.Next(rakamlar.Length)];
            }

            return pnr;
        }

        private void TemizleRezervasyon()
        {
            txtRezervasyonPnr.Text = PnrUret();
            cmbRezervasyonYolcu.SelectedIndex = -1;
            cmbRezervasyonUcus.SelectedIndex = -1;
            cmbRezervasyonDurum.SelectedItem = "Aktif";
            seciliRezervasyonId = 0;
            dgvRezervasyon.ClearSelection();
        }

        private void dgvRezervasyon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            seciliRezervasyonId = Convert.ToInt32(dgvRezervasyon.Rows[e.RowIndex].Cells["rezervasyon_id"].Value);
        }

        private void RezervasyonSatiriniAktar(DataGridViewRow satir)
        {
            seciliRezervasyonId = Convert.ToInt32(satir.Cells["rezervasyon_id"].Value);
            txtRezervasyonPnr.Text = satir.Cells["pnr"].Value.ToString();
            cmbRezervasyonYolcu.SelectedValue = satir.Cells["yolcu_id"].Value;
            cmbRezervasyonUcus.SelectedValue = satir.Cells["ucus_id"].Value;
            cmbRezervasyonDurum.SelectedItem = satir.Cells["durum"].Value.ToString();
        }

        private bool RezervasyonKontrol()
        {
            if (txtRezervasyonPnr.Text.Trim().Length != 6)
            {
                MessageBox.Show("PNR kodu 6 karakter olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbRezervasyonYolcu.SelectedValue == null || cmbRezervasyonUcus.SelectedValue == null || cmbRezervasyonDurum.SelectedItem == null)
            {
                MessageBox.Show("Yolcu, uçuş ve durum alanlarını seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnRezEkle_Click(object sender, EventArgs e)
        {
            if (!RezervasyonKontrol())
            {
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                using (SqlCommand komut = new SqlCommand("sp_Rezervasyon_Insert", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    komut.Parameters.AddWithValue("@pnr", txtRezervasyonPnr.Text.Trim().ToUpper());
                    komut.Parameters.AddWithValue("@yolcu_id", cmbRezervasyonYolcu.SelectedValue);
                    komut.Parameters.AddWithValue("@ucus_id", cmbRezervasyonUcus.SelectedValue);
                    komut.Parameters.AddWithValue("@durum", cmbRezervasyonDurum.SelectedItem.ToString());
                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Rezervasyon eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RezervasyonYukle();
                TemizleRezervasyon();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme sırasında hata oluştu: " + ex.Message);
            }
        }

        private void btnRezGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliRezervasyonId == 0)
            {
                MessageBox.Show("Güncellemek için listeden bir rezervasyon seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!RezervasyonKontrol())
            {
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                using (SqlCommand komut = new SqlCommand("sp_Rezervasyon_Update", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    komut.Parameters.AddWithValue("@rezervasyon_id", seciliRezervasyonId);
                    komut.Parameters.AddWithValue("@pnr", txtRezervasyonPnr.Text.Trim().ToUpper());
                    komut.Parameters.AddWithValue("@yolcu_id", cmbRezervasyonYolcu.SelectedValue);
                    komut.Parameters.AddWithValue("@ucus_id", cmbRezervasyonUcus.SelectedValue);
                    komut.Parameters.AddWithValue("@durum", cmbRezervasyonDurum.SelectedItem.ToString());
                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Rezervasyon güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RezervasyonYukle();
                TemizleRezervasyon();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme sırasında hata oluştu: " + ex.Message);
            }
        }

        private void btnRezSil_Click(object sender, EventArgs e)
        {
            if (seciliRezervasyonId == 0)
            {
                MessageBox.Show("Silmek için listeden bir rezervasyon seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Seçili rezervasyon silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                using (SqlCommand komut = new SqlCommand("sp_Rezervasyon_Delete", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    komut.Parameters.AddWithValue("@rezervasyon_id", seciliRezervasyonId);
                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Rezervasyon silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RezervasyonYukle();
                TemizleRezervasyon();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme sırasında hata oluştu: " + ex.Message);
            }
        }

        private void btnRezGuncellemeBaslat_Click(object sender, EventArgs e)
        {
            if (dgvRezervasyon.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellemek için bir rezervasyon seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            RezervasyonSatiriniAktar(dgvRezervasyon.SelectedRows[0]);
        }

        private void btnBiletListele_Click(object sender, EventArgs e)
        {
            BiletYukle();
            TemizleBilet();
        }

        private void BiletYukle()
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                using (SqlCommand komut = new SqlCommand("sp_Bilet_Select", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adaptor = new SqlDataAdapter(komut);
                    DataTable tablo = new DataTable();
                    adaptor.Fill(tablo);
                    dgvBilet.DataSource = tablo;
                }

                KolonGizle(dgvBilet, "bilet_id", "rezervasyon_id");
                lblBiletBilgi.Visible = false;
                BiletComboDoldur();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Biletler listelenirken hata oluştu: " + ex.Message);
            }
        }

        private void BiletComboDoldur()
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                using (SqlCommand komut = new SqlCommand("sp_Bilet_Select", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adaptor = new SqlDataAdapter(komut);
                    DataTable tablo = new DataTable();
                    adaptor.Fill(tablo);
                    GosterimEkle(tablo, "pnr", "yolcu", "ucus_kodu");
                    cmbOdemeBilet.DataSource = tablo;
                    cmbOdemeBilet.SelectedIndex = -1;
                    cmbBagajBilet.DataSource = tablo.Copy();
                    cmbBagajBilet.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bilet listesi yüklenirken hata oluştu: " + ex.Message);
            }
        }

        private void TemizleBilet()
        {
            cmbBiletRezervasyon.SelectedIndex = -1;
            txtBiletKoltuk.Clear();
            cmbBiletSinif.SelectedItem = "Ekonomi";
            numBiletFiyat.Value = 0;
            seciliBiletId = 0;
            dgvBilet.ClearSelection();
        }

        private void dgvBilet_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            seciliBiletId = Convert.ToInt32(dgvBilet.Rows[e.RowIndex].Cells["bilet_id"].Value);
        }

        private void BiletSatiriniAktar(DataGridViewRow satir)
        {
            seciliBiletId = Convert.ToInt32(satir.Cells["bilet_id"].Value);
            cmbBiletRezervasyon.SelectedValue = satir.Cells["rezervasyon_id"].Value;
            txtBiletKoltuk.Text = satir.Cells["koltuk_no"].Value.ToString();
            cmbBiletSinif.SelectedItem = satir.Cells["sinif"].Value.ToString();
            numBiletFiyat.Value = Convert.ToDecimal(satir.Cells["fiyat"].Value);
        }

        private bool BiletKontrol()
        {
            if (cmbBiletRezervasyon.SelectedValue == null)
            {
                MessageBox.Show("Rezervasyon seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (txtBiletKoltuk.Text.Trim() == "")
            {
                MessageBox.Show("Koltuk numarasını girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbBiletSinif.SelectedItem == null)
            {
                MessageBox.Show("Bilet sınıfı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (numBiletFiyat.Value <= 0)
            {
                MessageBox.Show("Bilet fiyatı sıfırdan büyük olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnBiletEkle_Click(object sender, EventArgs e)
        {
            if (!BiletKontrol())
            {
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                using (SqlCommand komut = new SqlCommand("sp_Bilet_Insert", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    komut.Parameters.AddWithValue("@rezervasyon_id", cmbBiletRezervasyon.SelectedValue);
                    komut.Parameters.AddWithValue("@koltuk_no", txtBiletKoltuk.Text.Trim().ToUpper());
                    komut.Parameters.AddWithValue("@sinif", cmbBiletSinif.SelectedItem.ToString());
                    komut.Parameters.AddWithValue("@fiyat", numBiletFiyat.Value);
                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Bilet oluşturuldu.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                BiletYukle();
                UcusYukle();
                TemizleBilet();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme sırasında hata oluştu: " + ex.Message);
            }
        }

        private void btnBiletGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliBiletId == 0)
            {
                MessageBox.Show("Güncellemek için listeden bir bilet seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!BiletKontrol())
            {
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                using (SqlCommand komut = new SqlCommand("sp_Bilet_Update", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    komut.Parameters.AddWithValue("@bilet_id", seciliBiletId);
                    komut.Parameters.AddWithValue("@koltuk_no", txtBiletKoltuk.Text.Trim().ToUpper());
                    komut.Parameters.AddWithValue("@sinif", cmbBiletSinif.SelectedItem.ToString());
                    komut.Parameters.AddWithValue("@fiyat", numBiletFiyat.Value);
                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Bilet güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                BiletYukle();
                TemizleBilet();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme sırasında hata oluştu: " + ex.Message);
            }
        }

        private void btnBiletSil_Click(object sender, EventArgs e)
        {
            if (seciliBiletId == 0)
            {
                MessageBox.Show("Silmek için listeden bir bilet seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Seçili bilet silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                using (SqlCommand komut = new SqlCommand("sp_Bilet_Delete", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    komut.Parameters.AddWithValue("@bilet_id", seciliBiletId);
                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Bilet silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                BiletYukle();
                UcusYukle();
                TemizleBilet();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme sırasında hata oluştu: " + ex.Message);
            }
        }

        private void btnBiletGuncellemeBaslat_Click(object sender, EventArgs e)
        {
            if (dgvBilet.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellemek için bir bilet seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            BiletSatiriniAktar(dgvBilet.SelectedRows[0]);
        }

        private void btnOdemeListele_Click(object sender, EventArgs e)
        {
            OdemeYukle();
            TemizleOdeme();
        }

        private void OdemeYukle()
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                using (SqlCommand komut = new SqlCommand("sp_Odeme_Select", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adaptor = new SqlDataAdapter(komut);
                    DataTable tablo = new DataTable();
                    adaptor.Fill(tablo);
                    dgvOdeme.DataSource = tablo;
                }

                KolonGizle(dgvOdeme, "odeme_id", "bilet_id");
                lblOdemeBilgi.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ödemeler listelenirken hata oluştu: " + ex.Message);
            }
        }

        private void TemizleOdeme()
        {
            cmbOdemeBilet.SelectedIndex = -1;
            numOdemeTutar.Value = 0;
            cmbOdemeTuru.SelectedIndex = -1;
            seciliOdemeId = 0;
            dgvOdeme.ClearSelection();
        }

        private void dgvOdeme_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            seciliOdemeId = Convert.ToInt32(dgvOdeme.Rows[e.RowIndex].Cells["odeme_id"].Value);
        }

        private void OdemeSatiriniAktar(DataGridViewRow satir)
        {
            seciliOdemeId = Convert.ToInt32(satir.Cells["odeme_id"].Value);
            cmbOdemeBilet.SelectedValue = satir.Cells["bilet_id"].Value;
            numOdemeTutar.Value = Convert.ToDecimal(satir.Cells["tutar"].Value);
            cmbOdemeTuru.SelectedItem = satir.Cells["odeme_turu"].Value.ToString();
        }

        private bool OdemeKontrol()
        {
            if (cmbOdemeBilet.SelectedValue == null)
            {
                MessageBox.Show("Bilet seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (numOdemeTutar.Value <= 0)
            {
                MessageBox.Show("Tutar sıfırdan büyük olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbOdemeTuru.SelectedItem == null)
            {
                MessageBox.Show("Ödeme türü seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnOdemeEkle_Click(object sender, EventArgs e)
        {
            if (!OdemeKontrol())
            {
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                using (SqlCommand komut = new SqlCommand("sp_Odeme_Insert", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    komut.Parameters.AddWithValue("@bilet_id", cmbOdemeBilet.SelectedValue);
                    komut.Parameters.AddWithValue("@tutar", numOdemeTutar.Value);
                    komut.Parameters.AddWithValue("@odeme_turu", cmbOdemeTuru.SelectedItem.ToString());
                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Ödeme eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                OdemeYukle();
                TemizleOdeme();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme sırasında hata oluştu: " + ex.Message);
            }
        }

        private void btnOdemeGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliOdemeId == 0)
            {
                MessageBox.Show("Güncellemek için listeden bir ödeme seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!OdemeKontrol())
            {
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                using (SqlCommand komut = new SqlCommand("sp_Odeme_Update", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    komut.Parameters.AddWithValue("@odeme_id", seciliOdemeId);
                    komut.Parameters.AddWithValue("@bilet_id", cmbOdemeBilet.SelectedValue);
                    komut.Parameters.AddWithValue("@tutar", numOdemeTutar.Value);
                    komut.Parameters.AddWithValue("@odeme_turu", cmbOdemeTuru.SelectedItem.ToString());
                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Ödeme güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                OdemeYukle();
                TemizleOdeme();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme sırasında hata oluştu: " + ex.Message);
            }
        }

        private void btnOdemeSil_Click(object sender, EventArgs e)
        {
            if (seciliOdemeId == 0)
            {
                MessageBox.Show("Silmek için listeden bir ödeme seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Seçili ödeme silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                using (SqlCommand komut = new SqlCommand("sp_Odeme_Delete", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    komut.Parameters.AddWithValue("@odeme_id", seciliOdemeId);
                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Ödeme silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                OdemeYukle();
                TemizleOdeme();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme sırasında hata oluştu: " + ex.Message);
            }
        }

        private void btnOdemeGuncellemeBaslat_Click(object sender, EventArgs e)
        {
            if (dgvOdeme.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellemek için bir ödeme seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            OdemeSatiriniAktar(dgvOdeme.SelectedRows[0]);
        }

        private void btnBagajListele_Click(object sender, EventArgs e)
        {
            BagajYukle();
            TemizleBagaj();
        }

        private void BagajYukle()
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                using (SqlCommand komut = new SqlCommand("sp_Bagaj_Select", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adaptor = new SqlDataAdapter(komut);
                    DataTable tablo = new DataTable();
                    adaptor.Fill(tablo);
                    dgvBagaj.DataSource = tablo;
                }

                KolonGizle(dgvBagaj, "bagaj_id", "bilet_id");
                lblBagajBilgi.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bagajlar listelenirken hata oluştu: " + ex.Message);
            }
        }

        private void TemizleBagaj()
        {
            cmbBagajBilet.SelectedIndex = -1;
            numBagajAgirlik.Value = 15;
            cmbBagajTuru.SelectedIndex = -1;
            numBagajUcret.Value = 0;
            seciliBagajId = 0;
            dgvBagaj.ClearSelection();
        }

        private void dgvBagaj_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            seciliBagajId = Convert.ToInt32(dgvBagaj.Rows[e.RowIndex].Cells["bagaj_id"].Value);
        }

        private void BagajSatiriniAktar(DataGridViewRow satir)
        {
            seciliBagajId = Convert.ToInt32(satir.Cells["bagaj_id"].Value);
            cmbBagajBilet.SelectedValue = satir.Cells["bilet_id"].Value;
            numBagajAgirlik.Value = Convert.ToDecimal(satir.Cells["agirlik_kg"].Value);
            cmbBagajTuru.SelectedItem = satir.Cells["bagaj_turu"].Value.ToString();
            numBagajUcret.Value = Convert.ToDecimal(satir.Cells["ucret"].Value);
        }

        private bool BagajKontrol()
        {
            if (cmbBagajBilet.SelectedValue == null)
            {
                MessageBox.Show("Bilet seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (numBagajAgirlik.Value <= 0)
            {
                MessageBox.Show("Bagaj ağırlığı sıfırdan büyük olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbBagajTuru.SelectedItem == null)
            {
                MessageBox.Show("Bagaj türü seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnBagajEkle_Click(object sender, EventArgs e)
        {
            if (!BagajKontrol())
            {
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                using (SqlCommand komut = new SqlCommand("sp_Bagaj_Insert", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    komut.Parameters.AddWithValue("@bilet_id", cmbBagajBilet.SelectedValue);
                    komut.Parameters.AddWithValue("@agirlik_kg", numBagajAgirlik.Value);
                    komut.Parameters.AddWithValue("@bagaj_turu", cmbBagajTuru.SelectedItem.ToString());
                    komut.Parameters.AddWithValue("@ucret", numBagajUcret.Value);
                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Bagaj kaydı eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                BagajYukle();
                TemizleBagaj();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme sırasında hata oluştu: " + ex.Message);
            }
        }

        private void btnBagajGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliBagajId == 0)
            {
                MessageBox.Show("Güncellemek için listeden bir bagaj kaydı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!BagajKontrol())
            {
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                using (SqlCommand komut = new SqlCommand("sp_Bagaj_Update", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    komut.Parameters.AddWithValue("@bagaj_id", seciliBagajId);
                    komut.Parameters.AddWithValue("@bilet_id", cmbBagajBilet.SelectedValue);
                    komut.Parameters.AddWithValue("@agirlik_kg", numBagajAgirlik.Value);
                    komut.Parameters.AddWithValue("@bagaj_turu", cmbBagajTuru.SelectedItem.ToString());
                    komut.Parameters.AddWithValue("@ucret", numBagajUcret.Value);
                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Bagaj kaydı güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                BagajYukle();
                TemizleBagaj();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme sırasında hata oluştu: " + ex.Message);
            }
        }

        private void btnBagajSil_Click(object sender, EventArgs e)
        {
            if (seciliBagajId == 0)
            {
                MessageBox.Show("Silmek için listeden bir bagaj kaydı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Seçili bagaj kaydı silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                using (SqlCommand komut = new SqlCommand("sp_Bagaj_Delete", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    komut.Parameters.AddWithValue("@bagaj_id", seciliBagajId);
                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Bagaj kaydı silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                BagajYukle();
                TemizleBagaj();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme sırasında hata oluştu: " + ex.Message);
            }
        }

        private void btnBagajGuncellemeBaslat_Click(object sender, EventArgs e)
        {
            if (dgvBagaj.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellemek için bir bagaj kaydı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            BagajSatiriniAktar(dgvBagaj.SelectedRows[0]);
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show("Oturumu kapatıp başlangıç ekranına dönmek istiyor musunuz?", "Çıkış Yap", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                CikisYapildi = true;
                this.Close();
            }
        }
    }
}
