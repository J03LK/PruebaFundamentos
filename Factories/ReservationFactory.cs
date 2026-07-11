using System;
using HotelReservations.Models;
using HotelReservations.Strategies;

namespace HotelReservations.Factories
{
    public static class ReservationFactory
    {
        public static (Reservation, IRateStrategy) CreateReservation(
            string id,
            string guestName,
            string roomType,
            int nights,
            string rateType)
        {
            Reservation reservation = new Reservation
            {
                Id = id,
                GuestName = guestName,
                RoomType = roomType,
                Nights = nights,
                RateType = rateType,
                Status = ReservationStatus.Creada
            };

            IRateStrategy strategy;

            switch (rateType)
            {
                case "temporadaAlta":
                    strategy = new RackRateStrategy();
                    break;

                case "temporadaBaja":
                    strategy = new LowSeasonRateStrategy();
                    break;

                case "corporativa":
                    strategy = new CorporateRateStrategy();
                    break;

                default:
                    throw new Exception("Tipo de tarifa inválido");
            }

            return (reservation, strategy);
        }
    }
}
