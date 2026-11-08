namespace WindowBusiness.Model.AIModel
{
    public class LiquidPreparationParameter
    {
        public string SourceLabware { get; set; } = string.Empty;
        public int SourceWell { get; set; }
        public decimal Volume { get; set; }
        public string DestinationLabware { get; set; } = string.Empty;
        public int DestinationWell { get; set; }
        public decimal DispenseHeight { get; set; }
        public decimal DispenseSpeed { get; set; }
    }
}
