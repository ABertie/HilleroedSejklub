using HillerødSejklubLib.Models;
using Newtonsoft.Json.Linq;
using System.Xml.Linq;

namespace TestHillerrødSejlklub
{
    [TestClass]
    public class TestBooking
    {
        [TestMethod]
        public void TestCreateBooking()
        {
            Boat boat = new Boat("Boblen", "Sejlbåd", "Model 1", "15HK påhængsmotor", new DateOnly(2021, 1, 1), 10, 30, 3000);
            Address address = new Address("Bølgevej", "7 st", "Trekroner", "4000", "Roskilde");
            Member member = new Member("Emil Storm", 33, "91833902", "EmilStorm@gmail.com", address, true, "member");

            DateTime startDate = new DateTime(2026, 12, 10);
            DateTime endDate = new DateTime(2026, 12, 15);

            Booking booking = new Booking(1, boat, address, startDate, endDate, member);

            Assert.IsNotNull(booking);
            Assert.AreEqual(1, booking.Id);
            Assert.AreEqual(startDate, booking.StartDate);
            Assert.AreEqual(endDate, booking.EndDate);
        }
    }
}
