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
        private string name;
        private string type;
        private string model;
        private string engine;
        private DateOnly manufactureDate;
        private double length;
        private double width;
        private double weight;

        [TestInitialize]
        public void Initialize() { 
            name = "Grete";
            type = "Sejlbåd";
            model = "Maxi 77";
            engine = "Volvo Penta MB-10/100S";
            manufactureDate = new DateOnly(1972, 1, 1);
            length = 7.7;
            width = 2.5;
            weight = 2000;
            boat = new(name, type, model, engine, manufactureDate, length, width, weight);
        }
        #endregion

        [TestMethod]
        public void TestBoatConstructor()
        {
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
            Assert.AreEqual(name, boat.Name);
            Assert.ThrowsExactly<ArgumentException>(() => boat.Name = null);
            Assert.ThrowsExactly<ArgumentException>(() => boat.Name = "  ");
        }

        [TestMethod]
        public void TestBoatType()
        {
            Assert.AreEqual(type, boat.Type);
            Assert.ThrowsExactly<ArgumentException>(() => boat.Type = null);
            Assert.ThrowsExactly<ArgumentException>(() => boat.Type = "  ");
        }

        [TestMethod]
        public void TestBoatModel()
        {
            Assert.AreEqual(model, boat.Model);
            Assert.ThrowsExactly<ArgumentException>(() => boat.Model = null);
            Assert.ThrowsExactly<ArgumentException>(() => boat.Model = "  ");
        }

        [TestMethod]
        public void TestBoatEngine()
        {
            Assert.AreEqual(engine, boat.Engine);
            Assert.ThrowsExactly<ArgumentException>(() => boat.Engine = null);
            Assert.ThrowsExactly<ArgumentException>(() => boat.Engine = "  ");
        }

        [TestMethod]
        public void TestBoatManufactureDate()
        {
            Assert.AreEqual(manufactureDate, boat.ManufactureDate);
            Assert.ThrowsExactly<ArgumentNullException>(() => boat.ManufactureDate = DateOnly.MinValue);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => boat.ManufactureDate = DateOnly.FromDateTime(DateTime.Now).AddDays(1));
        }

        [TestMethod]
        public void TestLength()
        {
            Assert.AreEqual(length, boat.Length);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => boat.Length = 0);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => boat.Length = -1);
        }

        [TestMethod]
        public void TestWidth()
        {
            Assert.AreEqual(width, boat.Width);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => boat.Width = 0);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => boat.Width = -1);
        }

        [TestMethod]
        public void TestWeight()
        {
            Assert.AreEqual(weight, boat.Weight);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => boat.Weight = 0);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => boat.Weight = -1);
        }
        #endregion

    }
}
