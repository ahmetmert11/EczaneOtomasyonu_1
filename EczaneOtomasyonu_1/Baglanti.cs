using System.Data.SqlClient;

namespace EczaneOtomasyonu_1
{
    public static class Baglanti
    {
        private static readonly string ConnectionString =
            @"Server=localhost;Database=EczaneOtomasyonu;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection BaglantiGetir()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}