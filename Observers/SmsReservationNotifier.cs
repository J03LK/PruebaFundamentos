using System;
using HotelReservations.Models;

namespace HotelReservations.Observers
{
    public class SmsReservationNotifier : IReservationObserver
    {
        public void OnStatusChanged(
            Reservation reservation,
            ReservationStatus newStatus)
        {
            Console.WriteLine(
                $"SMS: Reserva {reservation.Id} confirmada");
        }
    }
}
