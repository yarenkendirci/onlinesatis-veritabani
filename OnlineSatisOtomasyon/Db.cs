using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace OnlineSatisOtomasyon
{
    // Veritabanı işlemleri: bağlantı cümlesi App.config'ten okunur,
    // tüm işlemler stored procedure ile yapılır.
    public static class Db
    {
        public static string BaglantiCumlesi
        {
            get { return ConfigurationManager.ConnectionStrings["OnlineSatisConnectionString"].ConnectionString; }
        }

        // Bağlantıyı açar ve durumunun Open olup olmadığını döndürür
        public static bool BaglantiAcik()
        {
            using (SqlConnection baglanti = new SqlConnection(BaglantiCumlesi))
            {
                baglanti.Open();
                return baglanti.State == ConnectionState.Open;
            }
        }

        // Sonuç döndüren stored procedure'ü çalıştırır, sonucu DataTable olarak verir
        // Örnek: Db.Tablo("sp_UrunListele")
        public static DataTable Tablo(string komut, params object[] parametreler)
        {
            using (SqlConnection baglanti = new SqlConnection(BaglantiCumlesi))
            using (SqlCommand cmd = Komut(komut, baglanti, parametreler))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Ekle, Güncelle, Sil gibi sonuç döndürmeyen stored procedure'leri çalıştırır
        // Örnek: Db.Calistir("sp_KategoriEkle", "@KategoriAdi", "Kitap")
        public static int Calistir(string komut, params object[] parametreler)
        {
            using (SqlConnection baglanti = new SqlConnection(BaglantiCumlesi))
            using (SqlCommand cmd = Komut(komut, baglanti, parametreler))
            {
                baglanti.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // Tek bir değer döndüren stored procedure'ü çalıştırır
        public static object Deger(string komut, params object[] parametreler)
        {
            using (SqlConnection baglanti = new SqlConnection(BaglantiCumlesi))
            using (SqlCommand cmd = Komut(komut, baglanti, parametreler))
            {
                baglanti.Open();
                return cmd.ExecuteScalar();
            }
        }

        // Parametreler ad-değer çiftleri halinde gelir: "@Ad", deger, "@Soyad", deger ...
        private static SqlCommand Komut(string komut, SqlConnection baglanti, object[] parametreler)
        {
            SqlCommand cmd = new SqlCommand(komut, baglanti);
            cmd.CommandType = CommandType.StoredProcedure;

            for (int i = 0; i + 1 < parametreler.Length; i += 2)
            {
                string ad = parametreler[i].ToString();
                if (!ad.StartsWith("@")) ad = "@" + ad;
                cmd.Parameters.AddWithValue(ad, parametreler[i + 1] ?? DBNull.Value);
            }
            return cmd;
        }
    }
}
