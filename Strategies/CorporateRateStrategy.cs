using HotelReservations.Models;

namespace HotelReservations.Strategies
{
    public class CorporateRateStrategy : IRateStrategy
    {
        public double CalculateCost(Reservation reservation)
        {
            return reservation.Nights * 60;
        }
    }
}
