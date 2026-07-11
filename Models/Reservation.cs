namespace HotelReservations.Models
{
    public class Reservation
    {
        public string Id { get; set; }
        public string GuestName { get; set; }
        public string RoomType { get; set; }
        public int Nights { get; set; }
        public string RateType { get; set; }
        public ReservationStatus Status { get; set; }
        public double TotalCost { get; set; }
    }
}
