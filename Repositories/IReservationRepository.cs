using System.Collections.Generic;
using HotelReservations.Models;

namespace HotelReservations.Repositories
{
    public interface IReservationRepository
    {
        void Save(Reservation reservation);
        Reservation? GetById(string id);
        List<Reservation> GetAll();
        void UpdateStatus(string id, ReservationStatus newStatus);
    }
}
