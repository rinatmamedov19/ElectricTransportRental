namespace ElectricTransportRental
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } // Добавьте это
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public decimal Balance { get; set; }

        // Или можно сделать свойство только для чтения
        public string FullName => $"{FirstName} {LastName}";
    }
}