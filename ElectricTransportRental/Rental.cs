using System;

namespace ElectricTransportRental
{
    public class Rental
    {
        private static int _nextId = 1; // Статическая переменная для генерации ID

        public int Id { get; set; }
        public User User { get; set; }
        public ElectricVehicle Vehicle { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public TimeSpan Duration { get; set; }
        public decimal TotalCost { get; set; }

        public Rental()
        {
            Id = _nextId++;
            StartTime = DateTime.Now;
        }
    }
}