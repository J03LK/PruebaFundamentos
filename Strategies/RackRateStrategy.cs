using HotelReservations.Models;

namespace HotelReservations.Strategies
{
    public class RackRateStrategy : IRateStrategy
    {
        public double CalculateCost(Reservation reservation)
        {
            return reservation.Nights * 80 * 1.20;
        }
    }
}
