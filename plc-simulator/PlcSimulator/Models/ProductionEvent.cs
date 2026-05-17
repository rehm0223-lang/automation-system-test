namespace PlcSimulator.Models
{
    public class ProductionEvent
    {
        public string Line { get; set; } =  string.Empty;
        public string Machine { get; set; } =  string.Empty;
        public double Temperature { get; set; }
        public double Pressure { get; set; }
        public double Speed { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }

    }
}   