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
            int id = 1;
            string name = "Fenja";
            int age = 20;
            string phonenumber = "12345678";
            string email = "Fenja@gamil.com";
            Address address = new("Æblevej", "1", "Æbleby", "1000", "FrugtKomune");  
            bool boatLicence = true;
            string roll = "Admin";
            #endregion

            #region Act 
            Member member = new Member(id, name, age, phonenumber, email, address, boatLicence, roll);
            #endregion

            #region Assert

            #endregion
        }
    }
}
