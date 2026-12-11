namespace TestHillerrødSejlklub
{
    [TestClass]
    public sealed class TestAddress
    {
        [TestMethod]
        public void TestAddressConstructor()
        {
            string road = "Æblevej";
            string roadNumber = "1";
            string city = "Æbleby";
            string postalCode = "1000";
            string municipality = "Frugtkomune";

            Address address = new Address(road, roadNumber, city, postalCode, municipality);

            Assert.AreSame(road, address.Road);
            Assert.AreSame(roadNumber, address.RoadNumber);
            Assert.AreSame(city, address.City);
            Assert.AreSame(postalCode, address.PostalCode);
            Assert.AreSame(municipality, address.Municipality);
        }


        [TestMethod]
        public void TestAddressRoad()
        {
            string road = "Æblevej";
            Address address = new Address(road, "1", "Æbleby", "1000", "Frugtkomune");

            Assert.AreEqual(road, address.Road);
            Assert.ThrowsExactly<ArgumentException>(() => address.Road = null);
            Assert.ThrowsExactly<ArgumentException>(() => address.Road = "  ");

        }

        [TestMethod]
        public void TestAddressRoadNumber()
        {
            string roadNumber = "1";
            Address address = new Address("Æblevej", roadNumber, "Æbleby", "1000", "Frugtkomune");

            Assert.AreEqual(roadNumber, address.RoadNumber);
            Assert.ThrowsExactly<ArgumentException>(() => address.RoadNumber = null);
            Assert.ThrowsExactly<ArgumentException>(() => address.RoadNumber = "  ");

        }

        [TestMethod]
        public void TestAddressCity()
        {
            string city = "Æbleby";
            Address address = new Address("Æblevej", "1", city, "1000", "Frugtkomune");

            Assert.AreEqual(city, address.City);
            Assert.ThrowsExactly<ArgumentException>(() => address.City = null);
            Assert.ThrowsExactly<ArgumentException>(() => address.City = "  ");

        }

        [TestMethod]
        public void TestAddressPostalCode()
        {
            string postalCode = "1000";
            Address address = new Address("Æblevej", "1", "Æbleby", postalCode, "Frugtkomune");

            Assert.AreEqual(postalCode, address.PostalCode);
            Assert.ThrowsExactly<ArgumentException>(() => address.PostalCode = null);
            Assert.ThrowsExactly<ArgumentException>(() => address.PostalCode = "  ");
        }


        [TestMethod]
        public void TestAddressMunicipality()
        {
            string municipality = "Frugtkomune";
            Address address = new Address("Æblevej", "1", "Æbleby", "1000", municipality);

            Assert.AreEqual(municipality, address.Municipality);
            Assert.ThrowsExactly<ArgumentException>(() => address.Municipality = null);
            Assert.ThrowsExactly<ArgumentException>(() => address.Municipality = "  ");
        }
    }
}
