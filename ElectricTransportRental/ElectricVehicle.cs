namespace ElectricTransportRental
{
    public class ElectricVehicle
    {
        public int Id { get; set; }  // Должно быть Id, а не 1d
        public string Name { get; set; }
        public string Type { get; set; }  // Должно быть Type, а не type
        public decimal PricePerMinute { get; set; }  // Должно быть PricePerMinute
        public bool IsAvailable { get; set; } = true;
    }
}