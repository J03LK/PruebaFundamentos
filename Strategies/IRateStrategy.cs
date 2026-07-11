using HotelReservations.Models;

namespace HotelReservations.Strategies
{
    public interface IRateStrategy
    {
        double CalculateCost(Reservation reservation);
    }
}
