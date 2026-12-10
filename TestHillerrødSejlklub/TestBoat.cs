using HillerødSejklubLib;
using Newtonsoft.Json.Linq;
using System.Xml.Linq;

namespace TestHillerrødSejlklub
{
    [TestClass]
    public class TestBoat
    {
        #region Initialize
        private Boat boat;
        private Service repaire;
        private Service maintenance;

        [TestInitialize]
        public void Initialize()
        {
            string name = "Grete";
            string type = "Sejlbåd";
            string model = "Maxi 77";
            string engine = "Volvo Penta MB-10/100S";
            DateOnly manufactureDate = new(1972, 1, 1);
            double length = 7.7;
            double width = 2.5;
            double weight = 2000;
            repaire = new Repaire("mast", new DateTime(2026, 11, 5, 12, 30, 0), new DateTime(2027, 1, 13, 13, 0, 0), "Bådservice Aps", new Address("Geminivej", "2", "Greve", "2670", "Greve"));
            maintenance = new Maintenance("Antifouling paint", new(2026, 1, 14, 16, 0, 0), "Bådservice Aps", new Address("Geminivej", "2", "Greve", "2670", "Greve"));

            boat = new(name, type, model, engine, manufactureDate, length, width, weight);
            boat.AddService(repaire);
        }
        #endregion

        [TestMethod]
        public void TestBoatConstructor()
        {
            string name = "Grete";
            string type = "Sejlbåd";
            string model = "Maxi 77";
            string engine = "Volvo Penta MB-10/100S";
            DateOnly manufactureDate = new DateOnly(1972, 1, 1);
            double length = 7.7;
            double width = 2.5;
            double weight = 2000;

            Assert.AreEqual(name, boat.Name);
            Assert.AreEqual(type, boat.Type);
            Assert.AreEqual(model, boat.Model);
            Assert.AreEqual(engine, boat.Engine);
            Assert.AreEqual(manufactureDate, boat.ManufactureDate);
            Assert.AreEqual(length, boat.Length);
            Assert.AreEqual(width, boat.Width);
            Assert.AreEqual(weight, boat.Weight);
        }

        #region Properties test
        [TestMethod]
        public void TestId()
        {
            #region Arrange
            int id = 5;
            #endregion

            #region Act
            boat.Id = id;
            #endregion

            #region Assert
            Assert.AreEqual(id, boat.Id);
            #endregion
        }

        [TestMethod]
        public void TestBoatName()
        {
            Assert.ThrowsExactly<ArgumentException>(() => boat.Name = null);
            Assert.ThrowsExactly<ArgumentException>(() => boat.Name = "  ");
        }

        [TestMethod]
        public void TestBoatType()
        {
            Assert.ThrowsExactly<ArgumentException>(() => boat.Type = null);
            Assert.ThrowsExactly<ArgumentException>(() => boat.Type = "  ");
        }

        [TestMethod]
        public void TestBoatModel()
        {
            Assert.ThrowsExactly<ArgumentException>(() => boat.Model = null);
            Assert.ThrowsExactly<ArgumentException>(() => boat.Model = "  ");
        }

        [TestMethod]
        public void TestBoatEngine()
        {
            Assert.ThrowsExactly<ArgumentException>(() => boat.Engine = null);
            Assert.ThrowsExactly<ArgumentException>(() => boat.Engine = "  ");
        }

        [TestMethod]
        public void TestBoatManufactureDate()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => boat.ManufactureDate = DateOnly.MinValue);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => boat.ManufactureDate = DateOnly.FromDateTime(DateTime.Now).AddDays(1));
        }

        [TestMethod]
        public void TestLength()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => boat.Length = 0);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => boat.Length = -1);
        }

        [TestMethod]
        public void TestWidth()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => boat.Width = 0);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => boat.Width = -1);
        }

        [TestMethod]
        public void TestWeight()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => boat.Weight = 0);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => boat.Weight = -1);
        }
        #endregion

        #region Method test
        [TestMethod]
        public void TestAddService()
        {
            #region Arrange
            int lengthBefore = boat.GetAllService().Count;
            #endregion

            #region Act
            boat.AddService(maintenance);
            int lengthAfter = boat.GetAllService().Count;
            #endregion

            #region Assert
            Assert.AreEqual(lengthBefore + 1, lengthAfter);
            #endregion
        }

        [TestMethod]
        public void TestGetService()
        {
            Assert.AreSame(repaire, boat.GetService(1));
            Assert.ThrowsExactly<Exception>(() => boat.GetService(5));
        }

        [TestMethod]
        public void TestGetAllService()
        {
            boat.AddService(maintenance);
            Assert.HasCount(2, boat.GetAllService());
        }

        [TestMethod]
        public void TestGetFutereService()
        {
            #region Arrange
            int countOfExpectedResult = 1;
            #endregion

            #region Act
            boat.AddService(maintenance);
            #endregion

            #region Assert
            Assert.HasCount(countOfExpectedResult, boat.GetFutereService());
            #endregion
        }

        [TestMethod]
        public void TestGetPastService()
        {
            #region Arrange
            int countOfExpectedResult = 1;
            #endregion

            #region Act
            boat.AddService(maintenance);
            #endregion

            #region Assert
            Assert.HasCount(countOfExpectedResult, boat.GetPastService());
            #endregion
        }

        [TestMethod]
        public void TestUpdateService()
        {
            #region Arrange
            Service newRepaire = new Repaire("propeller", new DateTime(2026, 11, 5, 12, 30, 0), new DateTime(2027, 1, 13, 13, 0, 0), "Bådservice Aps", new Address("Geminivej", "2", "Greve", "2670", "Greve"));
            #endregion

            #region Act
            boat.UpdateService(1, newRepaire);
            #endregion

            #region Assert
            Assert.AreEqual(newRepaire, boat.GetService(1));
            Assert.ThrowsExactly<Exception>(() => boat.UpdateService(5, newRepaire));
            #endregion
        }

        [TestMethod]
        public void TestDeleteService()
        {
            #region Arrange
            int lengthBefore = boat.GetAllService().Count;
            #endregion

            #region Act
            boat.DeleteService(1);
            int lengthAfter = boat.GetAllService().Count;
            #endregion

            #region Assert
            Assert.AreEqual(lengthBefore - 1, lengthAfter);
            Assert.ThrowsExactly<Exception>(() => boat.DeleteService(5));
            #endregion
        }
        #endregion
    }
}
