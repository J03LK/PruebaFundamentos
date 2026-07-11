using System;
using System.Collections.Generic;
using HotelReservations.Factories;
using HotelReservations.Models;
using HotelReservations.Observers;
using HotelReservations.Repositories;
using HotelReservations.Strategies;

namespace HotelReservations
{
    class Program
    {
        static void Main()
        {
            ProcessReservation();
        }

        static void ProcessReservation()
        {
            var repository =
                new ReservationRepository();

            List<IReservationObserver> observers =
                new List<IReservationObserver>()
                {
                    new EmailReservationNotifier(),
                    new SmsReservationNotifier()
                };

            var result =
                ReservationFactory.CreateReservation(
                    "R001",
                    "Kevin",
                    "Suite",
                    3,
                    "temporadaAlta");

            Reservation reservation = result.Item1;
            IRateStrategy strategy = result.Item2;

            reservation.TotalCost =
                strategy.CalculateCost(reservation);

            repository.Save(reservation);

            reservation.Status =
                ReservationStatus.Confirmada;

            Console.WriteLine(
                $"Reserva creada. Total: {reservation.TotalCost}");

            foreach (var observer in observers)
            {
                observer.OnStatusChanged(
                    reservation,
                    ReservationStatus.Confirmada);
            }
        }
    }
}
