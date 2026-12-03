using System;
using System.Collections.Generic;
using System.Text;

namespace HillerødSejklubLib
{
    public class Bookings
    {
        private Dictionary<int, Booking> catalog;

        public Bookings()
        {
            catalog = new Dictionary<int, Booking>();
        }

        public int nextId()
        {
            return catalog.Count + 1;
        }

       public Booking MakeANewBooking(Boat boat, Address location, DateTime startDate, DateTime endDate, Member renter)
        {
            int id = nextId();
            Booking booking = new Booking(id, boat, location, startDate, endDate, renter);
            catalog.Add(id, booking);
            return booking;
        }
        public Booking GetBooking(int id)
        {
            if (catalog.ContainsKey(id))
            {
                return catalog[id];
            }
            else
            {
                throw new Exception($"Booking with id {id} not found.");
            }
        }
        public void RemoveBooking(int id)
        {
            if (catalog.ContainsKey(id))
            {
                catalog.Remove(id);
            }
            else
            {
                throw new Exception($"Booking with id {id} not found.");
            }
        }
        public List<Booking> GetAllBookings()
        {
            return new List<Booking>(catalog.Values);
        }

        //public List<Booking> GetAllBookingsbyBoat(Boat Id)
        //{
        //    List<Booking> bookingsByBoat = new List<Booking>();
        //    foreach (var booking in catalog.Values)
        //    {
        //        if (booking.Boat.Id == .Id)
        //        {
        //            bookingsByBoat.Add(booking);
        //        }
        //    }
        //    return bookingsByBoat;
        //}

       
        
        

    }
}
