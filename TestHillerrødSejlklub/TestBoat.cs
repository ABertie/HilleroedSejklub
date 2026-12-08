using HillerødSejklubLib;
using System.Xml.Linq;

namespace TestHillerrødSejlklub
{
    [TestClass]
    public class TestBoat
    {
        [TestMethod]
        public void TestBoatConstructor()
        {
            #region Arrange
            string name = "Grete";
            string type = "Sejlbåd";
            string model = "Maxi 77";
            string engine = "Volvo Penta MB-10/100S";
            DateTime manufactureDate = new(1972, 0, 0);
            double length = 7.7;
            double width = 2.5;
            double weight = 2000;
            #endregion

            #region Act
            Boat boat = new(name, type, model, engine, manufactureDate, length, width, weight);
            #endregion

            #region Assert
            Assert.AreEqual(name, boat.Name);
            Assert.AreEqual(type, boat.Type);
            Assert.AreEqual(model, boat.Model);
            Assert.AreEqual(engine, boat.Engine);
            Assert.AreEqual(manufactureDate, boat.ManufactureDate);
            Assert.AreEqual(length, boat.Length);
            Assert.AreEqual(width, boat.Width);
            Assert.AreEqual(weight, boat.Weight);


            #endregion
        }

        public void TestBoatName()
        {
            #region Arrange
            string name = "Grete";
            Boat boat = new(name, "Sejlbåd", "Maxi 77", "Volvo Penta MB-10/100S", new DateTime(1972, 0, 0), 7.7, 2.5, 2000);
            #endregion

            #region Act
            #endregion

            #region Assert
            Assert.AreEqual(name, boat.Name);
            Assert.ThrowsExactly<ArgumentException>(() => boat.Name = null);
            Assert.ThrowsExactly<ArgumentException>(() => boat.Name = "  ");
            #endregion
        }
    }
}
