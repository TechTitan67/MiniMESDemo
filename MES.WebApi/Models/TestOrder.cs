namespace MES.WebApi.Models
{
    public class TestOrder
    {
        // Identity
        public string? FiberId { get; set; }

        // Lifecycle state
        public string Status { get; set; } = "Pending";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedAt { get; set; }

        // Latest measurement data
        public object? LatestResult { get; set; }
    }
}