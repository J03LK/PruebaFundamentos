using HotelReservations.Models;

namespace HotelReservations.Observers
{
    public interface IReservationObserver
    {
        void OnStatusChanged(Reservation reservation, ReservationStatus newStatus);
    }
}
