namespace NovaCareDesk.Models;

public sealed class DashboardStats
{
    public int TotalRequests { get; set; }
    public int OpenRequests { get; set; }
    public int CriticalRequests { get; set; }
    public decimal MonthlyRevenue { get; set; }
}
