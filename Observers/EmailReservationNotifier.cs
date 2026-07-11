using System;
using HotelReservations.Models;

namespace HotelReservations.Observers
{
    public class EmailReservationNotifier : IReservationObserver
    {
        public void OnStatusChanged(
            Reservation reservation,
            ReservationStatus newStatus)
        {
            Console.WriteLine(
                $"EMAIL: Reserva {reservation.Id} confirmada");
        }
    }
}
