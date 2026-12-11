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

            Assert.AreEqual(road, address.Road);
            Assert.AreEqual(roadNumber, address.RoadNumber);
            Assert.AreEqual(city, address.City);
            Assert.AreEqual(postalCode, address.PostalCode);
            Assert.AreEqual(municipality, address.Municipality);




        }
    }
}
