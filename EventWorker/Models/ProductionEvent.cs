namespace EventWorker.Models
{
    public class ProductionEvent
    {
        public int Id { get; set; }
        public string Machine { get; set; } = string.Empty;
        public double Temperature { get; set; }
        public double Pressure { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        
    }
}