namespace NovaCareDesk.Models;

public sealed class ServiceRequest
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string DeviceName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Technician { get; set; } = string.Empty;
    public decimal EstimatedCost { get; set; }
    public DateTime RequestDate { get; set; }
    public string Notes { get; set; } = string.Empty;
}
