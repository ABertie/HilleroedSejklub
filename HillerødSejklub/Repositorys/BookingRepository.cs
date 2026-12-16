using HillerødSejklubLib.Models;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace HillerødSejklubLib.Repositorys
{
    public class BookingRepository
    {
        private int nextId = 1;
        private Dictionary<int, Booking> repository;

        public BookingRepository()
        {
            repository = new Dictionary<int, Booking>();
        }

        public Booking Add(Boat boat, Address location, DateTime startDate, DateTime endDate, Member renter)
        {
            CheckForDoubleBooking(0, boat, startDate, endDate);
            Booking booking = new Booking(nextId++, boat, location, startDate, endDate, renter);
            repository.Add(booking.Id, booking);
            return booking;
        }
        public Booking Get(int id)
        {
            if (repository.ContainsKey(id))
            {
                return repository[id];
            }
            else
            {
                throw new Exception($"Booking with id {id} not found.");
            }
        }
        public void Remove(int id)
        {
            if (repository.ContainsKey(id))
            {
                repository.Remove(id);
            }
            else
            {
                throw new Exception($"Booking with id {id} not found.");
            }
        }
        public List<Booking> GetAll()
        {
            return [.. repository.Values];
        }

        public List<Booking> GetAllByBoat(int boatId)
        {
            List<Booking> bookingsByBoat = [];
            foreach (Booking booking in repository.Values)
            {
                if (booking.Boat.Id == boatId)
                {
                    bookingsByBoat.Add(booking);
                }
            }
            return bookingsByBoat;
        }

        public void UpdateBooking(int id, Boat boat, Address location, DateTime startDate, DateTime endDate, Member renter)
        {
            if (repository.ContainsKey(id))

            {
                CheckForDoubleBooking(id, boat, startDate, endDate);
                Booking booking = repository[id];
                booking.Boat = boat;
                booking.Location = location;
                booking.StartDate = startDate;
                booking.EndDate = endDate;
                booking.Renter = renter;


            }
        }

        private void CheckForDoubleBooking(int bookingId, Boat boat, DateTime startDate, DateTime endDate)
        {
            foreach (Booking existing in repository.Values)
            {
                if (existing.Id != bookingId)
                {
                    if (existing.Boat.Id == boat.Id)
                    {
                        if (startDate < existing.EndDate)
                        {
                            if (endDate > existing.StartDate)
                            {
                                throw new InvalidOperationException(
                                    "This boat is already booked.");



                            }
                        }
                    }

                }
            }

        }
    }
}

