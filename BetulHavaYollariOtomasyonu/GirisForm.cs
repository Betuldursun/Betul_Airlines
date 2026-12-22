using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;

namespace BetulHavaYollariOtomasyonu
{
    public partial class GirisForm : Form
    {
        private string baglantiCumlesi = ConfigurationManager.ConnectionStrings["BetulHavaYollariDBConnectionString"].ConnectionString;

        public GirisForm()
        {
            InitializeComponent();
        }

        private void GirisForm_Load(object sender, EventArgs e)
        {
            try
            {
                string klasor = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                picUcak1.Image = Image.FromFile(Path.Combine(klasor, "Resources", "ucak_1.png"));
                picUcak2.Image = Image.FromFile(Path.Combine(klasor, "Resources", "ucak_1.png"));
            }
            catch
            {
            }
        }

        private void btnBaglan_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    baglanti.Open();

                    if (baglanti.State == ConnectionState.Open)
                    {
                        MessageBox.Show("1 saniye sonra yönlendirileceksiniz", "Bağlantı AÇIK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                Thread.Sleep(1000);

                MainForm anaForm = new MainForm();
                this.Hide();
                anaForm.ShowDialog();
                bool cikisYapildi = anaForm.CikisYapildi;
                anaForm.Dispose();

                if (cikisYapildi)
                {
                    this.Show();
                    this.Activate();
                }
                else
                {
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }
        }
    }
}
