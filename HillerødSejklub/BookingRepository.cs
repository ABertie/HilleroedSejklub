using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace HillerødSejklubLib
{
    public class BookingRepository
    {
        private int nextId;
        private Dictionary<int, Booking> repository;

        public BookingRepository()
        {
            repository = new Dictionary<int, Booking>();
        }

        public Booking Add(Boat boat, Address location, DateTime startDate, DateTime endDate, Member renter)
        {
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
            return new List<Booking>(repository.Values);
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
                Booking booking = repository[id];
                booking.Boat = boat;
                booking.Location = location;
                booking.StartDate = startDate;
                booking.EndDate = endDate;
                booking.Renter = renter;


            }

            else
            {
                throw new Exception($"the Id from the booking you're trying to update does not exist.");
            }

        }
    }

}

