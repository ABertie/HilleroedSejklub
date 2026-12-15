namespace TestHillerrødSejlklub;

[TestClass]
public class TestClubEventRegistration
{
    [TestMethod]
    public void TestClubEventRegistrationConstructor()
    {
        #region Arrange 
        Member member = new Member("Fenja", 20, "12345678", "Fenja@gmail.com", new Address("Æblevej", "1", "Æbleby", "1000", "FrugtKomune"), true, "Admin");
        ClubEvent clubEvent = new("Julefrokost", new DateTime(2026, 12, 12, 17, 30, 0), new("Julevej", "1", "Juleby", "1000", "JuleByKomune"), "Julefrokost med underholdning og god mad");
        int clubEventId = clubEvent.Id = 1;
        #endregion

        #region Act
        ClubEventRegistration clubEventRegistration = clubEvent.AddRegistration(member);
        #endregion

        #region Assert
        Assert.AreSame(member, clubEventRegistration.Member);
        Assert.AreEqual(clubEventId, clubEventRegistration.ClubEventId);
        #endregion
    }
}
