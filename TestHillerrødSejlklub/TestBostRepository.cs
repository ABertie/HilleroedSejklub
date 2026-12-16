using HillerødSejklubLib.Models;
using HillerødSejklubLib.Repositorys;
using Newtonsoft.Json.Linq;
using System.Xml.Linq;

namespace TestHillerrødSejlklub
{
    [TestClass]
    public class TestBoatRepository
    {
        private BoatRepository repository;
        private Boat boat;

        [TestInitialize]
        public void Initialize()
        { 
            boat = new("Grete", "Sejlbåd", "Maxi 77", "Volvo Penta MB-10/100S", new(1972, 1, 1), 7.7, 2.5, 2000);
            repository = new();
            repository.Add(boat);
        }

        [TestMethod]
        public void TestBoatRepositoryAdd()
        {
            #region Arrange
            int lengthBefore = repository.GetAll().Count;
            #endregion

            #region Act
            repository.Add(boat);
            int lengthAfter = repository.GetAll().Count;
            #endregion

            #region Assert
            Assert.AreEqual(lengthBefore + 1, lengthAfter);
            #endregion
        }

        [TestMethod]
        public void TestBoatRepositoryGet()
        {
            Assert.AreEqual(boat, repository.Get(1));
            Assert.ThrowsExactly<Exception>(() => repository.Get(5));
        }

        [TestMethod]
        public void TestBoatRepositoryGetAll()
        {
            repository.Add(boat);
            Assert.HasCount(2, repository.GetAll());
        }

        [TestMethod]
        public void TestBoatRepositoryUpdate()
        {
            #region Arrange
            Boat newboat = new("Dorte", "Sejlbåd", "Maxi 77", "Volvo Penta MB-10/100S", new(1972, 1, 1), 7.7, 2.5, 2000);
            #endregion

            #region Act
            repository.Update(1, newboat);
            #endregion

            #region Assert
            Assert.AreEqual(newboat, repository.Get(1));
            Assert.ThrowsExactly<Exception>(() => repository.Update(5, newboat));
            #endregion
        }

        [TestMethod]
        public void TestBoatRepositoryDelete()
        {
            #region Arrange
            int lengthBefore = repository.GetAll().Count;
            #endregion

            #region Act
            repository.Delete(1);
            int lengthAfter = repository.GetAll().Count;
            #endregion

            #region Assert
            Assert.AreEqual(lengthBefore - 1, lengthAfter);
            Assert.ThrowsExactly<Exception>(() => repository.Delete(5));
            #endregion
        }
    }
}
