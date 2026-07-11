using System.Collections.Generic;
using System.Linq;
using HotelReservations.Models;

namespace HotelReservations.Repositories
{
    public class ReservationRepository : IReservationRepository
    {
        private List<Reservation> reservations =
            new List<Reservation>();

        public void Save(Reservation reservation)
        {
            reservations.Add(reservation);
        }

        public Reservation? GetById(string id)
        {
            return reservations.FirstOrDefault(
                x => x.Id == id);
        }

        public List<Reservation> GetAll()
        {
            return reservations;
        }

        public void UpdateStatus(
            string id,
            ReservationStatus newStatus)
        {
            var reservation = GetById(id);

            if (reservation != null)
            {
                reservation.Status = newStatus;
            }
        }
    }
}
