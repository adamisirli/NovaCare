namespace NovaCareDesk.Data;

public static class DatabaseSettings
{
    // MSSQL LocalDB sunum bilgisayarlarinda ek kurulum istemeden calismasi icin tercih edildi.
    // Gerekirse sadece bu baglanti metnini kendi SQL Server instance'iniza gore degistirin.
    public const string MasterConnectionString =
        @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;TrustServerCertificate=True";

    public const string AppConnectionString =
        @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=NovaCareDeskDb;Integrated Security=True;TrustServerCertificate=True";
}
