using System.Net;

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
            string phonenumberMax = "123456789012";
            string email = "Fenja@gamil.com";
            Address address = new("Æblevej", "1", "Æbleby", "1000", "FrugtKomune");
            bool boatLicence = true;
            string roll = "Admin";
            #endregion

            #region Act 
            Member member = new Member(name, age, phonenumber, email, address, boatLicence, roll);
            #endregion

            #region Assert
            Assert.AreEqual(name, member.Name);
            Assert.ThrowsExactly<ArgumentException>(() => member.Name = null);
            Assert.ThrowsExactly<ArgumentException>(() => member.Name = "  ");

            Assert.AreEqual(age, member.Age);
            Assert.ThrowsExactly<ArgumentException>(() => member.Age = 0);
            Assert.ThrowsExactly<ArgumentException>(() => member.Age = 14);

            Assert.AreEqual(phonenumber, member.Phonenumber);
            member.Phonenumber = phonenumberMax;
            Assert.AreEqual(phonenumberMax, member.Phonenumber);
            Assert.ThrowsExactly<ArgumentException>(() => member.Phonenumber = null);
            Assert.ThrowsExactly<ArgumentException>(() => member.Phonenumber = "   ");
            Assert.ThrowsExactly<ArgumentException>(() => member.Phonenumber = "1234567");
            Assert.ThrowsExactly<ArgumentException>(() => member.Phonenumber = "1234567890123");

            Assert.AreEqual(email, member.Email);
            Assert.ThrowsExactly<ArgumentException>(() => member.Email = null);
            Assert.ThrowsExactly<ArgumentException>(() => member.Email = "  ");

            Assert.AreEqual(address, member.Address);

            Assert.AreEqual(boatLicence, member.BoatLicence);

            Assert.AreEqual(roll, member.Roll);
            Assert.ThrowsExactly<ArgumentException>(() => member.Roll = null);
            Assert.ThrowsExactly<ArgumentException>(() => member.Roll = "  ");
            #endregion
        }
    }
}
