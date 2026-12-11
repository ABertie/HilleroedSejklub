using System.Net;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TestHillerrødSejlklub
{
    [TestClass]
    public sealed class TestMember
    {
        [TestMethod]
        public void TestMemberConstructor()
        {
            #region Arrange 
            string name = "Fenja";
            int age = 20;
            string phonenumber = "123456789";
            string email = "Fenja@gmail.com";
            Address address = new("Æblevej", "1", "Æbleby", "1000", "FrugtKomune");
            bool boatLicence = true;
            string roll = "Admin";
            #endregion

            #region Act 
            Member member = new Member(name, age, phonenumber, email, address, boatLicence, roll);
            #endregion

            #region Assert
            Assert.AreEqual(name, member.Name);
            Assert.AreEqual(age, member.Age);
            Assert.AreEqual(phonenumber, member.Phonenumber);
            Assert.AreEqual(email, member.Email);
            Assert.AreEqual(address, member.Address);
            Assert.AreEqual(boatLicence, member.BoatLicence);
            #endregion
        }

        [TestMethod]
        public void TestMemberName()
        {
            string name = "Fenja";
            Member member = new(name, 20, "12345678", "Fena@gmail.com", new Address("Æblevej", "1", "Æbleby", "1000", "FrugtKomune"), true, "Admin");

            Assert.AreEqual(name, member.Name);
            Assert.ThrowsExactly<ArgumentException>(() => member.Name = null);
            Assert.ThrowsExactly<ArgumentException>(() => member.Name = "  ");
        }

        [TestMethod]
        public void TestMemberAge()
        {
            int age = 20;
            Member member = new("Fenja", age, "12345678", "Fena@gmail.com", new Address("Æblevej", "1", "Æbleby", "1000", "FrugtKomune"), true, "Admin");

            Assert.AreEqual(age, member.Age);
            Assert.ThrowsExactly<ArgumentException>(() => member.Age = 0);
            Assert.ThrowsExactly<ArgumentException>(() => member.Age = 14);
        }

        [TestMethod]
        public void TestMemberPhonenumber()
        {
            string phonenumber = "12345678";
            string phonenumberMax = "123456789012";
            Member member = new("Fenja", 20, phonenumber, "Fena@gmail.com", new Address("Æblevej", "1", "Æbleby", "1000", "FrugtKomune"), true, "Admin");

            Assert.AreEqual(phonenumber, member.Phonenumber);
            Assert.AreEqual(phonenumber, member.Phonenumber);
            member.Phonenumber = phonenumberMax;
            Assert.AreEqual(phonenumberMax, member.Phonenumber);
            Assert.ThrowsExactly<ArgumentException>(() => member.Phonenumber = null);
            Assert.ThrowsExactly<ArgumentException>(() => member.Phonenumber = "   ");
            Assert.ThrowsExactly<ArgumentException>(() => member.Phonenumber = "1234567");
            Assert.ThrowsExactly<ArgumentException>(() => member.Phonenumber = "1234567890123");

        }

        [TestMethod]
        public void TestMemberEmail()
        {
            string email = "Fena@gmail.com";
            Member member = new("Fenja", 20, "12345678", email, new Address("Æblevej", "1", "Æbleby", "1000", "FrugtKomune"), true, "Admin");

            Assert.AreEqual(email, member.Email);
            Assert.ThrowsExactly<ArgumentException>(() => member.Name = null);
            Assert.ThrowsExactly<ArgumentException>(() => member.Name = "  ");
        }

        [TestMethod]
        public void TestMemberRoll()
        {
            string roll = "Admin";
            Member member = new("Fenja", 20, "12345678", "Fena@gmail.com", new Address("Æblevej", "1", "Æbleby", "1000", "FrugtKomune"), true, roll);

            Assert.AreEqual(roll, member.Roll);
            Assert.ThrowsExactly<ArgumentException>(() => member.Name = null);
            Assert.ThrowsExactly<ArgumentException>(() => member.Name = "  ");
        }
    }
}
