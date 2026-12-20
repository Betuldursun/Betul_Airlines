using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace BetulHavaYollariOtomasyonu
{
    public partial class MainForm : Form
    {
        private int seciliUcusId = 0;
        private int seciliHavalimaniId = 0;
        private int seciliYolcuId = 0;
        private int seciliRezervasyonId = 0;
        private int seciliBiletId = 0;
        private int seciliOdemeId = 0;
        private int seciliBagajId = 0;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            GridGorunumleriniAyarla();
            ComboAyarlariniYap();
            ListeleriYukle();
            RaporGetir("sp_Rapor_UcusDoluluk");
            TemizleHavalimani();
            TemizleUcus();
            TemizleYolcu();
            TemizleRezervasyon();
            TemizleBilet();
            TemizleOdeme();
            TemizleBagaj();
        }

        #region Yardimci Metotlar

        private static void BilgiVer(string mesaj)
        {
            MessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static void UyariVer(string mesaj)
        {
            MessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static void HataGoster(Exception ex)
        {
            MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private static bool OnayAl(string mesaj)
        {
            return MessageBox.Show(mesaj, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        private void GridGorunumleriniAyarla()
        {
            DataGridView[] gridler = { dgvUcus, dgvHavalimani, dgvYolcu, dgvRezervasyon, dgvBilet, dgvOdeme, dgvBagaj, dgvRapor };
            foreach (DataGridView grid in gridler)
            {
                grid.BorderStyle = BorderStyle.FixedSingle;
                grid.BackgroundColor = Color.White;
                grid.EnableHeadersVisualStyles = false;
                grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 78, 140);
                grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(41, 78, 140);
                grid.ColumnHeadersHeight = 32;
                grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
                grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(210, 227, 247);
                grid.DefaultCellStyle.SelectionForeColor = Color.Black;
                grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(242, 246, 252);
                grid.RowTemplate.Height = 27;
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
                grid.AllowUserToResizeRows = false;
            }
        }

        private void ComboAyarlariniYap()
        {
            cmbYolcuCinsiyet.Items.Add("E");
            cmbYolcuCinsiyet.Items.Add("K");

            cmbRezervasyonDurum.Items.Add("Aktif");
            cmbRezervasyonDurum.Items.Add("Iptal");

            cmbBiletSinif.Items.Add("Ekonomi");
            cmbBiletSinif.Items.Add("Business");

            cmbOdemeTuru.Items.Add("KrediKarti");
            cmbOdemeTuru.Items.Add("Nakit");
            cmbOdemeTuru.Items.Add("Havale");

            cmbBagajTuru.Items.Add("El");
            cmbBagajTuru.Items.Add("Kayitli");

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

        // ComboBox'larda birden fazla alanı tek satırda göstermek için "Gosterim" kolonu ekler
        private static void GosterimEkle(DataTable tablo, params string[] kolonlar)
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

        private static void KolonGizle(DataGridView grid, params string[] kolonlar)
        {
            foreach (string kolon in kolonlar)
            {
                if (grid.Columns.Contains(kolon))
                {
                    grid.Columns[kolon].Visible = false;
                }
            }
        }

        private void ListeleriYukle()
        {
            HavalimaniYukle();
            UcusYukle();
            YolcuYukle();
            RezervasyonYukle();
            BiletYukle();
            OdemeYukle();
            BagajYukle();
        }

        #endregion

        #region Havalimani Islemleri

        private void HavalimaniYukle()
        {
            dgvHavalimani.DataSource = DbHelper.TabloGetir("sp_Havalimani_Select");
            KolonGizle(dgvHavalimani, "havalimani_id");
            HavalimaniComboDoldur();
        }

        private void HavalimaniComboDoldur()
        {
            DataTable tablo = DbHelper.TabloGetir("sp_Havalimani_Select");
            GosterimEkle(tablo, "kod", "ad", "sehir");
            cmbUcusKalkis.DataSource = tablo;
            cmbUcusKalkis.SelectedIndex = -1;
            cmbUcusVaris.DataSource = tablo.Copy();
            cmbUcusVaris.SelectedIndex = -1;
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
            if (e.RowIndex < 0) return;

            DataGridViewRow satir = dgvHavalimani.Rows[e.RowIndex];
            seciliHavalimaniId = Convert.ToInt32(satir.Cells["havalimani_id"].Value);
            txtHavKod.Text = satir.Cells["kod"].Value.ToString();
            txtHavAd.Text = satir.Cells["ad"].Value.ToString();
            txtHavSehir.Text = satir.Cells["sehir"].Value.ToString();
        }

        private void btnHavEkle_Click(object sender, EventArgs e)
        {
            try
            {
                DbHelper.Calistir("sp_Havalimani_Insert",
                    DbHelper.Param("@kod", txtHavKod.Text.Trim()),
                    DbHelper.Param("@ad", txtHavAd.Text.Trim()),
                    DbHelper.Param("@sehir", txtHavSehir.Text.Trim()));
                BilgiVer("Havalimanı eklendi.");
                HavalimaniYukle();
                TemizleHavalimani();
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnHavGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliHavalimaniId == 0)
            {
                UyariVer("Güncellemek için listeden bir havalimanı seçin.");
                return;
            }
            try
            {
                DbHelper.Calistir("sp_Havalimani_Update",
                    DbHelper.Param("@havalimani_id", seciliHavalimaniId),
                    DbHelper.Param("@kod", txtHavKod.Text.Trim()),
                    DbHelper.Param("@ad", txtHavAd.Text.Trim()),
                    DbHelper.Param("@sehir", txtHavSehir.Text.Trim()));
                BilgiVer("Havalimanı güncellendi.");
                HavalimaniYukle();
                TemizleHavalimani();
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnHavSil_Click(object sender, EventArgs e)
        {
            if (seciliHavalimaniId == 0)
            {
                UyariVer("Silmek için listeden bir havalimanı seçin.");
                return;
            }
            if (!OnayAl("Seçili havalimanı silinsin mi?")) return;

            try
            {
                DbHelper.Calistir("sp_Havalimani_Delete",
                    DbHelper.Param("@havalimani_id", seciliHavalimaniId));
                BilgiVer("Havalimanı silindi.");
                HavalimaniYukle();
                TemizleHavalimani();
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnHavTemizle_Click(object sender, EventArgs e)
        {
            TemizleHavalimani();
        }

        #endregion

        #region Ucus Islemleri

        private void UcusYukle()
        {
            dgvUcus.DataSource = DbHelper.TabloGetir("sp_Ucus_Select");
            KolonGizle(dgvUcus, "ucus_id", "kalkis_havalimani_id", "varis_havalimani_id",
                "kalkis_kod", "kalkis_sehir", "varis_kod", "varis_sehir");
            UcusComboDoldur();
        }

        private void UcusComboDoldur()
        {
            DataTable tablo = DbHelper.TabloGetir("sp_Ucus_Select");
            GosterimEkle(tablo, "ucus_kodu", "rota", "kalkis_zamani");
            cmbRezervasyonUcus.DataSource = tablo;
            cmbRezervasyonUcus.SelectedIndex = -1;
        }

        private void TemizleUcus()
        {
            txtUcusKodu.Clear();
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
            if (e.RowIndex < 0) return;

            DataGridViewRow satir = dgvUcus.Rows[e.RowIndex];
            seciliUcusId = Convert.ToInt32(satir.Cells["ucus_id"].Value);
            txtUcusKodu.Text = satir.Cells["ucus_kodu"].Value.ToString();
            cmbUcusKalkis.SelectedValue = satir.Cells["kalkis_havalimani_id"].Value;
            cmbUcusVaris.SelectedValue = satir.Cells["varis_havalimani_id"].Value;
            dtpUcusKalkis.Value = Convert.ToDateTime(satir.Cells["kalkis_zamani"].Value);
            dtpUcusVaris.Value = Convert.ToDateTime(satir.Cells["varis_zamani"].Value);
            numUcusFiyat.Value = Convert.ToDecimal(satir.Cells["temel_fiyat"].Value);
            numUcusKoltuk.Value = Convert.ToDecimal(satir.Cells["toplam_koltuk"].Value);
        }

        private bool UcusAlanlariniKontrolEt()
        {
            if (cmbUcusKalkis.SelectedValue == null || cmbUcusVaris.SelectedValue == null)
            {
                UyariVer("Kalkış ve varış havalimanı seçmelisiniz.");
                return false;
            }
            if (dtpUcusVaris.Value <= dtpUcusKalkis.Value)
            {
                UyariVer("Varış zamanı kalkış zamanından sonra olmalıdır.");
                return false;
            }
            return true;
        }

        private void btnUcusEkle_Click(object sender, EventArgs e)
        {
            if (!UcusAlanlariniKontrolEt()) return;

            try
            {
                DbHelper.Calistir("sp_Ucus_Insert",
                    DbHelper.Param("@ucus_kodu", txtUcusKodu.Text.Trim()),
                    DbHelper.Param("@kalkis_havalimani_id", cmbUcusKalkis.SelectedValue),
                    DbHelper.Param("@varis_havalimani_id", cmbUcusVaris.SelectedValue),
                    DbHelper.Param("@kalkis_zamani", dtpUcusKalkis.Value),
                    DbHelper.Param("@varis_zamani", dtpUcusVaris.Value),
                    DbHelper.Param("@temel_fiyat", numUcusFiyat.Value),
                    DbHelper.Param("@toplam_koltuk", Convert.ToInt16(numUcusKoltuk.Value)));
                BilgiVer("Uçuş eklendi.");
                UcusYukle();
                TemizleUcus();
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnUcusGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliUcusId == 0)
            {
                UyariVer("Güncellemek için listeden bir uçuş seçin.");
                return;
            }
            if (!UcusAlanlariniKontrolEt()) return;

            try
            {
                DbHelper.Calistir("sp_Ucus_Update",
                    DbHelper.Param("@ucus_id", seciliUcusId),
                    DbHelper.Param("@ucus_kodu", txtUcusKodu.Text.Trim()),
                    DbHelper.Param("@kalkis_havalimani_id", cmbUcusKalkis.SelectedValue),
                    DbHelper.Param("@varis_havalimani_id", cmbUcusVaris.SelectedValue),
                    DbHelper.Param("@kalkis_zamani", dtpUcusKalkis.Value),
                    DbHelper.Param("@varis_zamani", dtpUcusVaris.Value),
                    DbHelper.Param("@temel_fiyat", numUcusFiyat.Value),
                    DbHelper.Param("@toplam_koltuk", Convert.ToInt16(numUcusKoltuk.Value)));
                BilgiVer("Uçuş güncellendi.");
                UcusYukle();
                TemizleUcus();
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnUcusSil_Click(object sender, EventArgs e)
        {
            if (seciliUcusId == 0)
            {
                UyariVer("Silmek için listeden bir uçuş seçin.");
                return;
            }
            if (!OnayAl("Seçili uçuş silinsin mi?")) return;

            try
            {
                DbHelper.Calistir("sp_Ucus_Delete",
                    DbHelper.Param("@ucus_id", seciliUcusId));
                BilgiVer("Uçuş silindi.");
                UcusYukle();
                TemizleUcus();
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnUcusTemizle_Click(object sender, EventArgs e)
        {
            TemizleUcus();
        }

        #endregion

        #region Yolcu Islemleri

        private void YolcuYukle()
        {
            dgvYolcu.DataSource = DbHelper.TabloGetir("sp_Yolcu_Select");
            KolonGizle(dgvYolcu, "yolcu_id", "ad_soyad");
            YolcuComboDoldur();
        }

        private void YolcuComboDoldur()
        {
            DataTable tablo = DbHelper.TabloGetir("sp_Yolcu_Select");
            GosterimEkle(tablo, "ad_soyad", "tc");
            cmbRezervasyonYolcu.DataSource = tablo;
            cmbRezervasyonYolcu.SelectedIndex = -1;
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
            if (e.RowIndex < 0) return;

            DataGridViewRow satir = dgvYolcu.Rows[e.RowIndex];
            seciliYolcuId = Convert.ToInt32(satir.Cells["yolcu_id"].Value);
            txtYolcuTc.Text = satir.Cells["tc"].Value.ToString();
            txtYolcuAd.Text = satir.Cells["ad"].Value.ToString();
            txtYolcuSoyad.Text = satir.Cells["soyad"].Value.ToString();
            dtpYolcuDogum.Value = Convert.ToDateTime(satir.Cells["dogum_tarihi"].Value);
            cmbYolcuCinsiyet.SelectedItem = satir.Cells["cinsiyet"].Value.ToString();
            txtYolcuTelefon.Text = satir.Cells["telefon"].Value.ToString();
            txtYolcuEmail.Text = satir.Cells["email"].Value == DBNull.Value ? "" : satir.Cells["email"].Value.ToString();
        }

        private void btnYolcuEkle_Click(object sender, EventArgs e)
        {
            if (cmbYolcuCinsiyet.SelectedItem == null)
            {
                UyariVer("Cinsiyet seçmelisiniz.");
                return;
            }

            string email = txtYolcuEmail.Text.Trim();
            try
            {
                DbHelper.Calistir("sp_Yolcu_Insert",
                    DbHelper.Param("@tc", txtYolcuTc.Text.Trim()),
                    DbHelper.Param("@ad", txtYolcuAd.Text.Trim()),
                    DbHelper.Param("@soyad", txtYolcuSoyad.Text.Trim()),
                    DbHelper.Param("@dogum_tarihi", dtpYolcuDogum.Value.Date),
                    DbHelper.Param("@cinsiyet", cmbYolcuCinsiyet.SelectedItem),
                    DbHelper.Param("@telefon", txtYolcuTelefon.Text.Trim()),
                    DbHelper.Param("@email", email == "" ? null : email));
                BilgiVer("Yolcu eklendi.");
                YolcuYukle();
                TemizleYolcu();
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnYolcuGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliYolcuId == 0)
            {
                UyariVer("Güncellemek için listeden bir yolcu seçin.");
                return;
            }
            if (cmbYolcuCinsiyet.SelectedItem == null)
            {
                UyariVer("Cinsiyet seçmelisiniz.");
                return;
            }

            string email = txtYolcuEmail.Text.Trim();
            try
            {
                DbHelper.Calistir("sp_Yolcu_Update",
                    DbHelper.Param("@yolcu_id", seciliYolcuId),
                    DbHelper.Param("@tc", txtYolcuTc.Text.Trim()),
                    DbHelper.Param("@ad", txtYolcuAd.Text.Trim()),
                    DbHelper.Param("@soyad", txtYolcuSoyad.Text.Trim()),
                    DbHelper.Param("@dogum_tarihi", dtpYolcuDogum.Value.Date),
                    DbHelper.Param("@cinsiyet", cmbYolcuCinsiyet.SelectedItem),
                    DbHelper.Param("@telefon", txtYolcuTelefon.Text.Trim()),
                    DbHelper.Param("@email", email == "" ? null : email));
                BilgiVer("Yolcu güncellendi.");
                YolcuYukle();
                TemizleYolcu();
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnYolcuSil_Click(object sender, EventArgs e)
        {
            if (seciliYolcuId == 0)
            {
                UyariVer("Silmek için listeden bir yolcu seçin.");
                return;
            }
            if (!OnayAl("Seçili yolcu silinsin mi?")) return;

            try
            {
                DbHelper.Calistir("sp_Yolcu_Delete",
                    DbHelper.Param("@yolcu_id", seciliYolcuId));
                BilgiVer("Yolcu silindi.");
                YolcuYukle();
                TemizleYolcu();
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnYolcuTemizle_Click(object sender, EventArgs e)
        {
            TemizleYolcu();
        }

        #endregion

        #region Rezervasyon Islemleri

        private void RezervasyonYukle()
        {
            dgvRezervasyon.DataSource = DbHelper.TabloGetir("sp_Rezervasyon_Select");
            KolonGizle(dgvRezervasyon, "rezervasyon_id", "yolcu_id", "ucus_id");
            RezervasyonComboDoldur();
        }

        private void RezervasyonComboDoldur()
        {
            DataTable tablo = DbHelper.TabloGetir("sp_Rezervasyon_Select");
            GosterimEkle(tablo, "pnr", "yolcu", "durum");
            cmbBiletRezervasyon.DataSource = tablo;
            cmbBiletRezervasyon.SelectedIndex = -1;
        }

        private void TemizleRezervasyon()
        {
            txtRezervasyonPnr.Clear();
            cmbRezervasyonYolcu.SelectedIndex = -1;
            cmbRezervasyonUcus.SelectedIndex = -1;
            cmbRezervasyonDurum.SelectedIndex = -1;
            seciliRezervasyonId = 0;
            dgvRezervasyon.ClearSelection();
        }

        private void dgvRezervasyon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow satir = dgvRezervasyon.Rows[e.RowIndex];
            seciliRezervasyonId = Convert.ToInt32(satir.Cells["rezervasyon_id"].Value);
            txtRezervasyonPnr.Text = satir.Cells["pnr"].Value.ToString();
            cmbRezervasyonYolcu.SelectedValue = satir.Cells["yolcu_id"].Value;
            cmbRezervasyonUcus.SelectedValue = satir.Cells["ucus_id"].Value;
            cmbRezervasyonDurum.SelectedItem = satir.Cells["durum"].Value.ToString();
        }

        private bool RezervasyonAlanlariniKontrolEt()
        {
            if (cmbRezervasyonYolcu.SelectedValue == null || cmbRezervasyonUcus.SelectedValue == null || cmbRezervasyonDurum.SelectedItem == null)
            {
                UyariVer("Yolcu, uçuş ve durum alanlarını seçmelisiniz.");
                return false;
            }
            return true;
        }

        private void btnRezEkle_Click(object sender, EventArgs e)
        {
            if (!RezervasyonAlanlariniKontrolEt()) return;

            try
            {
                DbHelper.Calistir("sp_Rezervasyon_Insert",
                    DbHelper.Param("@pnr", txtRezervasyonPnr.Text.Trim()),
                    DbHelper.Param("@yolcu_id", cmbRezervasyonYolcu.SelectedValue),
                    DbHelper.Param("@ucus_id", cmbRezervasyonUcus.SelectedValue),
                    DbHelper.Param("@durum", cmbRezervasyonDurum.SelectedItem));
                BilgiVer("Rezervasyon eklendi.");
                RezervasyonYukle();
                TemizleRezervasyon();
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnRezGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliRezervasyonId == 0)
            {
                UyariVer("Güncellemek için listeden bir rezervasyon seçin.");
                return;
            }
            if (!RezervasyonAlanlariniKontrolEt()) return;

            try
            {
                DbHelper.Calistir("sp_Rezervasyon_Update",
                    DbHelper.Param("@rezervasyon_id", seciliRezervasyonId),
                    DbHelper.Param("@pnr", txtRezervasyonPnr.Text.Trim()),
                    DbHelper.Param("@yolcu_id", cmbRezervasyonYolcu.SelectedValue),
                    DbHelper.Param("@ucus_id", cmbRezervasyonUcus.SelectedValue),
                    DbHelper.Param("@durum", cmbRezervasyonDurum.SelectedItem));
                BilgiVer("Rezervasyon güncellendi.");
                RezervasyonYukle();
                TemizleRezervasyon();
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnRezSil_Click(object sender, EventArgs e)
        {
            if (seciliRezervasyonId == 0)
            {
                UyariVer("Silmek için listeden bir rezervasyon seçin.");
                return;
            }
            if (!OnayAl("Seçili rezervasyon silinsin mi?")) return;

            try
            {
                DbHelper.Calistir("sp_Rezervasyon_Delete",
                    DbHelper.Param("@rezervasyon_id", seciliRezervasyonId));
                BilgiVer("Rezervasyon silindi.");
                RezervasyonYukle();
                TemizleRezervasyon();
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnRezTemizle_Click(object sender, EventArgs e)
        {
            TemizleRezervasyon();
        }

        #endregion

        #region Bilet Islemleri

        private void BiletYukle()
        {
            dgvBilet.DataSource = DbHelper.TabloGetir("sp_Bilet_Select");
            KolonGizle(dgvBilet, "bilet_id", "rezervasyon_id");
            BiletComboDoldur();
        }

        private void BiletComboDoldur()
        {
            DataTable tablo = DbHelper.TabloGetir("sp_Bilet_Select");
            GosterimEkle(tablo, "pnr", "yolcu", "ucus_kodu");
            cmbOdemeBilet.DataSource = tablo;
            cmbOdemeBilet.SelectedIndex = -1;
            cmbBagajBilet.DataSource = tablo.Copy();
            cmbBagajBilet.SelectedIndex = -1;
        }

        private void TemizleBilet()
        {
            cmbBiletRezervasyon.SelectedIndex = -1;
            txtBiletKoltuk.Clear();
            cmbBiletSinif.SelectedIndex = -1;
            numBiletFiyat.Value = 0;
            seciliBiletId = 0;
            dgvBilet.ClearSelection();
        }

        private void dgvBilet_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow satir = dgvBilet.Rows[e.RowIndex];
            seciliBiletId = Convert.ToInt32(satir.Cells["bilet_id"].Value);
            cmbBiletRezervasyon.SelectedValue = satir.Cells["rezervasyon_id"].Value;
            txtBiletKoltuk.Text = satir.Cells["koltuk_no"].Value.ToString();
            cmbBiletSinif.SelectedItem = satir.Cells["sinif"].Value.ToString();
            numBiletFiyat.Value = Convert.ToDecimal(satir.Cells["fiyat"].Value);
        }

        private bool BiletAlanlariniKontrolEt()
        {
            if (cmbBiletRezervasyon.SelectedValue == null || cmbBiletSinif.SelectedItem == null)
            {
                UyariVer("Rezervasyon ve bilet sınıfı seçmelisiniz.");
                return false;
            }
            return true;
        }

        private void btnBiletEkle_Click(object sender, EventArgs e)
        {
            if (!BiletAlanlariniKontrolEt()) return;

            try
            {
                DbHelper.Calistir("sp_Bilet_Insert",
                    DbHelper.Param("@rezervasyon_id", cmbBiletRezervasyon.SelectedValue),
                    DbHelper.Param("@koltuk_no", txtBiletKoltuk.Text.Trim()),
                    DbHelper.Param("@sinif", cmbBiletSinif.SelectedItem),
                    DbHelper.Param("@fiyat", numBiletFiyat.Value));
                BilgiVer("Bilet oluşturuldu.");
                BiletYukle();
                UcusYukle();
                TemizleBilet();
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnBiletGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliBiletId == 0)
            {
                UyariVer("Güncellemek için listeden bir bilet seçin.");
                return;
            }
            if (cmbBiletSinif.SelectedItem == null)
            {
                UyariVer("Bilet sınıfı seçmelisiniz.");
                return;
            }

            try
            {
                DbHelper.Calistir("sp_Bilet_Update",
                    DbHelper.Param("@bilet_id", seciliBiletId),
                    DbHelper.Param("@koltuk_no", txtBiletKoltuk.Text.Trim()),
                    DbHelper.Param("@sinif", cmbBiletSinif.SelectedItem),
                    DbHelper.Param("@fiyat", numBiletFiyat.Value));
                BilgiVer("Bilet güncellendi.");
                BiletYukle();
                TemizleBilet();
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnBiletSil_Click(object sender, EventArgs e)
        {
            if (seciliBiletId == 0)
            {
                UyariVer("Silmek için listeden bir bilet seçin.");
                return;
            }
            if (!OnayAl("Seçili bilet silinsin mi? Uçuşta ilgili koltuk boşa çıkar.")) return;

            try
            {
                DbHelper.Calistir("sp_Bilet_Delete",
                    DbHelper.Param("@bilet_id", seciliBiletId));
                BilgiVer("Bilet silindi.");
                BiletYukle();
                UcusYukle();
                TemizleBilet();
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnBiletTemizle_Click(object sender, EventArgs e)
        {
            TemizleBilet();
        }

        #endregion

        #region Odeme Islemleri

        private void OdemeYukle()
        {
            dgvOdeme.DataSource = DbHelper.TabloGetir("sp_Odeme_Select");
            KolonGizle(dgvOdeme, "odeme_id", "bilet_id");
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
            if (e.RowIndex < 0) return;

            DataGridViewRow satir = dgvOdeme.Rows[e.RowIndex];
            seciliOdemeId = Convert.ToInt32(satir.Cells["odeme_id"].Value);
            cmbOdemeBilet.SelectedValue = satir.Cells["bilet_id"].Value;
            numOdemeTutar.Value = Convert.ToDecimal(satir.Cells["tutar"].Value);
            cmbOdemeTuru.SelectedItem = satir.Cells["odeme_turu"].Value.ToString();
        }

        private bool OdemeAlanlariniKontrolEt()
        {
            if (cmbOdemeBilet.SelectedValue == null || cmbOdemeTuru.SelectedItem == null)
            {
                UyariVer("Bilet ve ödeme türü seçmelisiniz.");
                return false;
            }
            return true;
        }

        private void btnOdemeEkle_Click(object sender, EventArgs e)
        {
            if (!OdemeAlanlariniKontrolEt()) return;

            try
            {
                DbHelper.Calistir("sp_Odeme_Insert",
                    DbHelper.Param("@bilet_id", cmbOdemeBilet.SelectedValue),
                    DbHelper.Param("@tutar", numOdemeTutar.Value),
                    DbHelper.Param("@odeme_turu", cmbOdemeTuru.SelectedItem));
                BilgiVer("Ödeme eklendi.");
                OdemeYukle();
                TemizleOdeme();
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnOdemeGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliOdemeId == 0)
            {
                UyariVer("Güncellemek için listeden bir ödeme seçin.");
                return;
            }
            if (!OdemeAlanlariniKontrolEt()) return;

            try
            {
                DbHelper.Calistir("sp_Odeme_Update",
                    DbHelper.Param("@odeme_id", seciliOdemeId),
                    DbHelper.Param("@bilet_id", cmbOdemeBilet.SelectedValue),
                    DbHelper.Param("@tutar", numOdemeTutar.Value),
                    DbHelper.Param("@odeme_turu", cmbOdemeTuru.SelectedItem));
                BilgiVer("Ödeme güncellendi.");
                OdemeYukle();
                TemizleOdeme();
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnOdemeSil_Click(object sender, EventArgs e)
        {
            if (seciliOdemeId == 0)
            {
                UyariVer("Silmek için listeden bir ödeme seçin.");
                return;
            }
            if (!OnayAl("Seçili ödeme silinsin mi?")) return;

            try
            {
                DbHelper.Calistir("sp_Odeme_Delete",
                    DbHelper.Param("@odeme_id", seciliOdemeId));
                BilgiVer("Ödeme silindi.");
                OdemeYukle();
                TemizleOdeme();
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnOdemeTemizle_Click(object sender, EventArgs e)
        {
            TemizleOdeme();
        }

        #endregion

        #region Bagaj Islemleri

        private void BagajYukle()
        {
            dgvBagaj.DataSource = DbHelper.TabloGetir("sp_Bagaj_Select");
            KolonGizle(dgvBagaj, "bagaj_id", "bilet_id");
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
            if (e.RowIndex < 0) return;

            DataGridViewRow satir = dgvBagaj.Rows[e.RowIndex];
            seciliBagajId = Convert.ToInt32(satir.Cells["bagaj_id"].Value);
            cmbBagajBilet.SelectedValue = satir.Cells["bilet_id"].Value;
            numBagajAgirlik.Value = Convert.ToDecimal(satir.Cells["agirlik_kg"].Value);
            cmbBagajTuru.SelectedItem = satir.Cells["bagaj_turu"].Value.ToString();
            numBagajUcret.Value = Convert.ToDecimal(satir.Cells["ucret"].Value);
        }

        private bool BagajAlanlariniKontrolEt()
        {
            if (cmbBagajBilet.SelectedValue == null || cmbBagajTuru.SelectedItem == null)
            {
                UyariVer("Bilet ve bagaj türü seçmelisiniz.");
                return false;
            }
            if (numBagajAgirlik.Value <= 0)
            {
                UyariVer("Bagaj ağırlığı sıfırdan büyük olmalıdır.");
                return false;
            }
            return true;
        }

        private void btnBagajEkle_Click(object sender, EventArgs e)
        {
            if (!BagajAlanlariniKontrolEt()) return;

            try
            {
                DbHelper.Calistir("sp_Bagaj_Insert",
                    DbHelper.Param("@bilet_id", cmbBagajBilet.SelectedValue),
                    DbHelper.Param("@agirlik_kg", numBagajAgirlik.Value),
                    DbHelper.Param("@bagaj_turu", cmbBagajTuru.SelectedItem),
                    DbHelper.Param("@ucret", numBagajUcret.Value));
                BilgiVer("Bagaj kaydı eklendi.");
                BagajYukle();
                TemizleBagaj();
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnBagajGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliBagajId == 0)
            {
                UyariVer("Güncellemek için listeden bir bagaj kaydı seçin.");
                return;
            }
            if (!BagajAlanlariniKontrolEt()) return;

            try
            {
                DbHelper.Calistir("sp_Bagaj_Update",
                    DbHelper.Param("@bagaj_id", seciliBagajId),
                    DbHelper.Param("@bilet_id", cmbBagajBilet.SelectedValue),
                    DbHelper.Param("@agirlik_kg", numBagajAgirlik.Value),
                    DbHelper.Param("@bagaj_turu", cmbBagajTuru.SelectedItem),
                    DbHelper.Param("@ucret", numBagajUcret.Value));
                BilgiVer("Bagaj kaydı güncellendi.");
                BagajYukle();
                TemizleBagaj();
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnBagajSil_Click(object sender, EventArgs e)
        {
            if (seciliBagajId == 0)
            {
                UyariVer("Silmek için listeden bir bagaj kaydı seçin.");
                return;
            }
            if (!OnayAl("Seçili bagaj kaydı silinsin mi?")) return;

            try
            {
                DbHelper.Calistir("sp_Bagaj_Delete",
                    DbHelper.Param("@bagaj_id", seciliBagajId));
                BilgiVer("Bagaj kaydı silindi.");
                BagajYukle();
                TemizleBagaj();
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnBagajTemizle_Click(object sender, EventArgs e)
        {
            TemizleBagaj();
        }

        #endregion

        #region Raporlar

        private void RaporGetir(string spAdi)
        {
            try
            {
                dgvRapor.DataSource = DbHelper.TabloGetir(spAdi);
                dgvRapor.ClearSelection();
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnRaporEnPahali_Click(object sender, EventArgs e)
        {
            RaporGetir("sp_Rapor_EnPahaliUcuslar");
        }

        private void btnRaporYolcuOzet_Click(object sender, EventArgs e)
        {
            RaporGetir("sp_Rapor_YolcuRezervasyonOzet");
        }

        private void btnRaporDoluluk_Click(object sender, EventArgs e)
        {
            RaporGetir("sp_Rapor_UcusDoluluk");
        }

        #endregion
    }
}
