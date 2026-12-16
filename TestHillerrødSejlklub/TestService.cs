using HillerødSejklubLib.Models;
using Newtonsoft.Json.Linq;
using System.Xml.Linq;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;

namespace TestHillerrødSejlklub
{
    [TestClass]
    public class TestService
    {
        private Service service;
        private Repaire repaire;
        private Maintenance maintenance;
        private string whatsBroken;
        private DateTime dateOfDiscovery;
        private string needOpkeep;
        private DateTime dateOfService;
        private string provider;
        private Address location;

        [TestInitialize]
        public void Initialize()
        {
            whatsBroken = "mast";
            dateOfDiscovery = new DateTime(2027, 1, 13, 13, 0, 0);
            needOpkeep = "Antifouling paint";
            dateOfService = new(2027, 1, 16, 14, 30, 0);
            provider = "Bådservice Aps";
            location = new Address("Geminivej", "2", "Greve", "2670", "Greve");
            service = new Maintenance(needOpkeep, dateOfService, provider, location);
            service.Id = 1;
            repaire = new Repaire(whatsBroken, dateOfDiscovery, dateOfService, provider, location);
            maintenance = new Maintenance(needOpkeep, dateOfService, provider, location); ;
        }

        [TestMethod]
        public void TestServiceConstructor()
        {
            Assert.AreEqual(1, service.Id);
            Assert.AreEqual(dateOfService, service.DateOfService);
            Assert.AreEqual(provider, service.Provider);
            Assert.AreEqual(location, service.Location);
        }

        [TestMethod]
        public void TestServiceRepire()
        {
            Assert.AreEqual(whatsBroken, repaire.WhatsBroken);
            Assert.AreEqual(dateOfDiscovery, repaire.DateOfDiscovery);
        }

        [TestMethod]
        public void TestServiceMaintenance()
        {
            Assert.AreEqual(needOpkeep, maintenance.NeedOpkeep);
        }

        [TestMethod]
        public void TestServiceWhatsBroken()
        {
            Assert.ThrowsExactly<ArgumentException>(() => repaire.WhatsBroken = null);
            Assert.ThrowsExactly<ArgumentException>(() => repaire.WhatsBroken = "  ");
        }

        [TestMethod]
        public void TestServiceDateOfDiscovery()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => repaire.DateOfDiscovery = DateTime.MinValue);
        }

        [TestMethod]
        public void TestServiceNeedOpkeep()
        {
            Assert.ThrowsExactly<ArgumentException>(() => maintenance.NeedOpkeep = null);
            Assert.ThrowsExactly<ArgumentException>(() => maintenance.NeedOpkeep = "  ");
        }

        [TestMethod]
        public void TestServiceDateOfService()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => service.DateOfService = DateTime.MinValue);
        }

        [TestMethod]
        public void TestServiceProvider()
        {
            Assert.ThrowsExactly<ArgumentException>(() => service.Provider = null);
            Assert.ThrowsExactly<ArgumentException>(() => service.Provider = "  ");
        }

        [TestMethod]
        public void TestServicLocation()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() => service.Location = null);
        }
    }
}
