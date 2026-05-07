namespace HotelManagementSystem.Models
{
    public class Room
    {
        public int Id { get; set; }
        public string RoomNumber { get; set; }
        public string RoomType { get; set; }
        public int Capacity { get; set; }
        public decimal PricePerNight { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }

        public override string ToString()
        {
            return $"Oda {RoomNumber} - {RoomType}";
        }
    }
}