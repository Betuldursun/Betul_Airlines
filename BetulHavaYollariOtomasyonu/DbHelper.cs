using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BetulHavaYollariOtomasyonu
{
    class DbHelper
    {
        private static string baglantiCumlesi =
            ConfigurationManager.ConnectionStrings["HavayoluBaglanti"].ConnectionString;

        // Listeleme gibi sonuc donduren stored procedure'ler icin
        public static DataTable TabloGetir(string spAdi, params SqlParameter[] parametreler)
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            using (SqlCommand komut = new SqlCommand(spAdi, baglanti))
            {
                komut.CommandType = CommandType.StoredProcedure;
                if (parametreler != null && parametreler.Length > 0)
                {
                    komut.Parameters.AddRange(parametreler);
                }

                using (SqlDataAdapter adaptor = new SqlDataAdapter(komut))
                {
                    DataTable tablo = new DataTable();
                    adaptor.Fill(tablo);
                    return tablo;
                }
            }
        }

        // Ekleme, guncelleme ve silme islemleri icin
        public static int Calistir(string spAdi, params SqlParameter[] parametreler)
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            using (SqlCommand komut = new SqlCommand(spAdi, baglanti))
            {
                komut.CommandType = CommandType.StoredProcedure;
                if (parametreler != null && parametreler.Length > 0)
                {
                    komut.Parameters.AddRange(parametreler);
                }

                baglanti.Open();
                object sonuc = komut.ExecuteScalar();
                if (sonuc == null || sonuc == DBNull.Value)
                {
                    return 0;
                }
                return Convert.ToInt32(sonuc);
            }
        }

        public static SqlParameter Param(string ad, object deger)
        {
            return new SqlParameter(ad, deger ?? DBNull.Value);
        }
    }
}
