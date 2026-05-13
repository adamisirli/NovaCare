using System.Data;
using System.Data.SqlClient;
using NovaCareDesk.Models;

namespace NovaCareDesk.Data;

public static class DatabaseHelper
{
    public static void InitializeDatabase()
    {
        EnsureDatabaseExists();
        EnsureTablesExist();
        SeedDefaultData();
    }

    public static bool ValidateLogin(string username, string password)
    {
        const string query = """
            SELECT COUNT(1)
            FROM Users
            WHERE Username = @Username AND Password = @Password AND IsActive = 1
            """;

        using SqlConnection connection = CreateConnection();
        using SqlCommand command = new(query, connection);
        command.Parameters.AddWithValue("@Username", username.Trim());
        command.Parameters.AddWithValue("@Password", password.Trim());

        connection.Open();
        int matchCount = Convert.ToInt32(command.ExecuteScalar());
        return matchCount > 0;
    }

    public static DataTable GetServiceRequests()
    {
        const string query = """
            SELECT
                Id,
                CustomerName AS [Musteri],
                DeviceName AS [Cihaz],
                Category AS [Kategori],
                Priority AS [Oncelik],
                Status AS [Durum],
                Technician AS [Teknisyen],
                EstimatedCost AS [Tahmini Tutar],
                RequestDate AS [Kayit Tarihi],
                Notes AS [Notlar]
            FROM ServiceRequests
            ORDER BY RequestDate DESC, Id DESC
            """;

        using SqlConnection connection = CreateConnection();
        using SqlDataAdapter adapter = new(query, connection);
        DataTable table = new();
        adapter.Fill(table);
        return table;
    }

    public static DashboardStats GetDashboardStats()
    {
        const string query = """
            SELECT
                COUNT(1) AS TotalRequests,
                SUM(CASE WHEN Status <> N'Tamamlandi' THEN 1 ELSE 0 END) AS OpenRequests,
                SUM(CASE WHEN Priority = N'Kritik' THEN 1 ELSE 0 END) AS CriticalRequests,
                SUM(CASE
                    WHEN MONTH(RequestDate) = MONTH(GETDATE()) AND YEAR(RequestDate) = YEAR(GETDATE())
                    THEN EstimatedCost ELSE 0 END) AS MonthlyRevenue
            FROM ServiceRequests
            """;

        using SqlConnection connection = CreateConnection();
        using SqlCommand command = new(query, connection);
        connection.Open();

        using SqlDataReader reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return new DashboardStats();
        }

        return new DashboardStats
        {
            TotalRequests = ReadInt(reader, "TotalRequests"),
            OpenRequests = ReadInt(reader, "OpenRequests"),
            CriticalRequests = ReadInt(reader, "CriticalRequests"),
            MonthlyRevenue = ReadDecimal(reader, "MonthlyRevenue")
        };
    }

    public static void AddServiceRequest(ServiceRequest request)
    {
        const string query = """
            INSERT INTO ServiceRequests
                (CustomerName, DeviceName, Category, Priority, Status, Technician, EstimatedCost, RequestDate, Notes)
            VALUES
                (@CustomerName, @DeviceName, @Category, @Priority, @Status, @Technician, @EstimatedCost, @RequestDate, @Notes)
            """;

        ExecuteNonQuery(query, request);
    }

    public static void UpdateServiceRequest(ServiceRequest request)
    {
        const string query = """
            UPDATE ServiceRequests
            SET
                CustomerName = @CustomerName,
                DeviceName = @DeviceName,
                Category = @Category,
                Priority = @Priority,
                Status = @Status,
                Technician = @Technician,
                EstimatedCost = @EstimatedCost,
                RequestDate = @RequestDate,
                Notes = @Notes
            WHERE Id = @Id
            """;

        ExecuteNonQuery(query, request);
    }

    public static void DeleteServiceRequest(int id)
    {
        const string query = "DELETE FROM ServiceRequests WHERE Id = @Id";

        using SqlConnection connection = CreateConnection();
        using SqlCommand command = new(query, connection);
        command.Parameters.AddWithValue("@Id", id);

        connection.Open();
        command.ExecuteNonQuery();
    }

    private static SqlConnection CreateConnection()
    {
        return new SqlConnection(DatabaseSettings.AppConnectionString);
    }

    private static void EnsureDatabaseExists()
    {
        const string query = """
            IF DB_ID(N'NovaCareDeskDb') IS NULL
            BEGIN
                CREATE DATABASE NovaCareDeskDb
            END
            """;

        using SqlConnection connection = new(DatabaseSettings.MasterConnectionString);
        using SqlCommand command = new(query, connection);
        connection.Open();
        command.ExecuteNonQuery();
    }

    private static void EnsureTablesExist()
    {
        const string query = """
            IF OBJECT_ID(N'Users', N'U') IS NULL
            BEGIN
                CREATE TABLE Users
                (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    FullName NVARCHAR(80) NOT NULL,
                    Username NVARCHAR(40) NOT NULL UNIQUE,
                    Password NVARCHAR(40) NOT NULL,
                    RoleName NVARCHAR(40) NOT NULL,
                    IsActive BIT NOT NULL DEFAULT 1
                )
            END

            IF OBJECT_ID(N'ServiceRequests', N'U') IS NULL
            BEGIN
                CREATE TABLE ServiceRequests
                (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    CustomerName NVARCHAR(80) NOT NULL,
                    DeviceName NVARCHAR(80) NOT NULL,
                    Category NVARCHAR(60) NOT NULL,
                    Priority NVARCHAR(20) NOT NULL,
                    Status NVARCHAR(30) NOT NULL,
                    Technician NVARCHAR(60) NOT NULL,
                    EstimatedCost DECIMAL(12,2) NOT NULL,
                    RequestDate DATETIME NOT NULL,
                    Notes NVARCHAR(250) NULL
                )
            END
            """;

        using SqlConnection connection = CreateConnection();
        using SqlCommand command = new(query, connection);
        connection.Open();
        command.ExecuteNonQuery();
    }

    private static void SeedDefaultData()
    {
        const string query = """
            IF NOT EXISTS (SELECT 1 FROM Users WHERE Username = N'admin')
            BEGIN
                INSERT INTO Users (FullName, Username, Password, RoleName, IsActive)
                VALUES (N'NovaCare Sistem Yoneticisi', N'admin', N'1234', N'Yonetici', 1)
            END

            IF NOT EXISTS (SELECT 1 FROM ServiceRequests)
            BEGIN
                INSERT INTO ServiceRequests
                    (CustomerName, DeviceName, Category, Priority, Status, Technician, EstimatedCost, RequestDate, Notes)
                VALUES
                    (N'Atlas Co-Work', N'Akilli Kilit Paneli', N'IoT Guvenlik', N'Kritik', N'Inceleniyor', N'Ece Demir', 4250, DATEADD(day, -1, GETDATE()), N'Gece giris loglari kontrol edilecek.'),
                    (N'Vega Klinik', N'Hasta Cagri Terminali', N'Saglik Teknolojisi', N'Yuksek', N'Planlandi', N'Mert Kaya', 3150, DATEADD(day, -3, GETDATE()), N'Yedek parca siparisi acildi.'),
                    (N'Luna Market', N'Soguk Zincir Sensoru', N'Perakende Sensor', N'Orta', N'Tamamlandi', N'Deniz Arslan', 1800, DATEADD(day, -8, GETDATE()), N'Kalibrasyon tamamlandi.'),
                    (N'Northline Lojistik', N'Arac Takip Modulu', N'Filo Takip', N'Kritik', N'Inceleniyor', N'Ece Demir', 5600, DATEADD(day, -12, GETDATE()), N'GPS paket kaybi raporlandi.'),
                    (N'Mira Otel', N'Enerji Izleme Unitesi', N'Enerji Yonetimi', N'Dusuk', N'Planlandi', N'Can Aksoy', 2400, DATEADD(day, -18, GETDATE()), N'Periyodik bakim randevusu.')
            END
            """;

        using SqlConnection connection = CreateConnection();
        using SqlCommand command = new(query, connection);
        connection.Open();
        command.ExecuteNonQuery();
    }

    private static void ExecuteNonQuery(string query, ServiceRequest request)
    {
        using SqlConnection connection = CreateConnection();
        using SqlCommand command = new(query, connection);

        command.Parameters.AddWithValue("@Id", request.Id);
        command.Parameters.AddWithValue("@CustomerName", request.CustomerName.Trim());
        command.Parameters.AddWithValue("@DeviceName", request.DeviceName.Trim());
        command.Parameters.AddWithValue("@Category", request.Category.Trim());
        command.Parameters.AddWithValue("@Priority", request.Priority.Trim());
        command.Parameters.AddWithValue("@Status", request.Status.Trim());
        command.Parameters.AddWithValue("@Technician", request.Technician.Trim());
        command.Parameters.AddWithValue("@EstimatedCost", request.EstimatedCost);
        command.Parameters.AddWithValue("@RequestDate", request.RequestDate);
        command.Parameters.AddWithValue("@Notes", request.Notes.Trim());

        connection.Open();
        command.ExecuteNonQuery();
    }

    private static int ReadInt(SqlDataReader reader, string columnName)
    {
        object value = reader[columnName];
        return value == DBNull.Value ? 0 : Convert.ToInt32(value);
    }

    private static decimal ReadDecimal(SqlDataReader reader, string columnName)
    {
        object value = reader[columnName];
        return value == DBNull.Value ? 0 : Convert.ToDecimal(value);
    }
}
