using HillerødSejklubLib;

namespace HillerødSejlklubLib.Tests
{
    public class BookingTests
    {
        [Fact]
        public void CreateBooking()
        {
            Boat boat = new Boat(123456, "Boblen", "Sejlbåd", "Model 1", "15HK påhængsmotor", 2021, 10, 30, 3000);
            Address address = new Address("Bølgevej", "7 st", "Trekroner", "4000", "Roskilde");
            Member member = new Member("Emil Storm", "91833902", "EmilStorm@gmail.com", address, "ja");

            DateTime startDate = new DateTime(2026, 12, 10);
            DateTime endDate = new DateTime(2026, 12, 15);

            Booking booking = new Booking(1, boat, address, startDate, endDate, member);

            Assert.NotNull(booking);
            Assert.Equal(1, booking.Id);
            Assert.Equal(startDate, booking.StartDate);
            Assert.Equal(endDate, booking.EndDate);
        }
    }
}
