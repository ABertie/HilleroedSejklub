using System.Diagnostics.Metrics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TestHillerrødSejlklub;

[TestClass]
public class TestClubEvent
{
    [TestMethod]
    public void TestClubEventConstructor()
    {
        #region Arrange 
        string eventName = "JuleFrokost";
        DateTime date = new DateTime(2026, 12, 12, 17, 30, 0);
        Address place = new("Julevej", "1", "Juleby", "1000", "JuleByKomune");
        string description = "Julefrokost med underholdning og god mad";
        #endregion

        #region Act
        ClubEvent clubEvent = new ClubEvent(eventName, date, place, description);
        #endregion


        #region Assert
        Assert.AreSame(eventName, clubEvent.EventName);
        Assert.AreEqual(date, clubEvent.Date);
        Assert.AreEqual(place, clubEvent.Place);
        Assert.AreSame(description, clubEvent.Description);
        #endregion
    }

    [TestMethod]
    public void TestClubEventName()
    {
        string clubEventName = "Julefrokost";
        ClubEvent clubEvent = new(clubEventName, new DateTime(2026, 12, 12, 17, 30, 0), new("Julevej", "1", "Juleby", "1000", "JuleByKomune"), "Julefrokost med underholdning og god mad");

        Assert.AreEqual(clubEventName, clubEvent.EventName);
        Assert.ThrowsExactly<ArgumentException>(() => clubEvent.EventName = null);
        Assert.ThrowsExactly<ArgumentException>(() => clubEvent.EventName = "  ");
    }


    [TestMethod]
    public void TestClubEventDate()
    {
        DateTime date = new DateTime(2026, 12, 12, 17, 30, 0);
        ClubEvent clubEvent = new("Julefrokost", date, new("Julevej", "1", "Juleby", "1000", "JuleByKomune"), "Julefrokost med underholdning og god mad");

        Assert.AreEqual(date, clubEvent.Date);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => clubEvent.Date = DateTime.MinValue);
    }

    [TestMethod]
    public void TestClubEventPlace()
    {
        Address place = new("Julevej", "1", "Juleby", "1000", "JuleByKomune");
        ClubEvent clubEvent = new("Julefrokost", new(2026, 12, 12, 17, 30, 0), place, "Julefrokost med underholdning og god mad");

        Assert.AreEqual(place, clubEvent.Place);
        Assert.ThrowsExactly<ArgumentNullException>(() => clubEvent.Place = null);

    }


    [TestMethod]
    public void TestClubEventDescrpition()
    {
        string clubEventDescription = "Julefrokost med underholdning og god mad";
        ClubEvent clubEvent = new("Julefrokost", new DateTime(2026, 12, 12, 17, 30, 0), new("Julevej", "1", "Juleby", "1000", "JuleByKomune"), clubEventDescription);

        Assert.AreEqual(clubEventDescription, clubEvent.Description);
        Assert.ThrowsExactly<ArgumentException>(() => clubEvent.EventName = null);
        Assert.ThrowsExactly<ArgumentException>(() => clubEvent.EventName = "  ");
    }


    [TestMethod]
    public void TestClubEventAddRegistration()
    {
        {
            #region Arrange 
            ClubEvent clubEvent = new("Julefrokost", new DateTime(2026, 12, 12, 17, 30, 0), new("Julevej", "1", "Juleby", "1000", "JuleByKomune"), "Julefrokost med underholdning og god mad");
            //ClubEvent clubEvent2 = new("Påskefrokost", new DateTime(2026, 12, 12, 17, 30, 0), new("Påskevej", "1", "Påskeby", "1000", "PåskeByKomune"), "Påskefrokost med underholdning og god mad");
            int lengthBefore = clubEvent.Registrations.Count;
            #endregion

            #region Act 
            clubEvent.AddRegistration(new Member("Fenja", 20, "12345678", "Fenja@gmail.com", new Address("Æblevej", "1", "Æbleby", "1000", "FrugtKomune"), true, "Admin"));
            int lengthAfter = clubEvent.Registrations.Count;
            #endregion

            #region Assert
            Assert.AreEqual(lengthBefore + 1, lengthAfter);
            #endregion
        }
    }

    [TestMethod]
    public void TestClubEventGetRegistrationByMemberId()
    {
        ClubEvent clubEvent = new("Julefrokost", new DateTime(2026, 12, 12, 17, 30, 0), new("Julevej", "1", "Juleby", "1000", "JuleByKomune"), "Julefrokost med underholdning og god mad");
        Member member = new("Fenja", 20, "12345678", "Fenja@gmail.com", new Address("Æblevej", "1", "Æbleby", "1000", "FrugtKomune"), true, "Admin");
        member.Id = 1;

        ClubEventRegistration registration = clubEvent.AddRegistration(member);

        Assert.AreSame(registration, clubEvent.GetRegistrationByMemberId(1));
        Assert.ThrowsExactly<Exception>(() => clubEvent.GetRegistrationByMemberId(5));
    }

    [TestMethod]
    public void TestClubEventDeleteRegistration()
    {
        #region Arrange 
        ClubEvent clubEvent = new("Julefrokost", new DateTime(2026, 12, 12, 17, 30, 0), new("Julevej", "1", "Juleby", "1000", "JuleByKomune"), "Julefrokost med underholdning og god mad");
        Member member = new("Fenja", 20, "12345678", "Fenja@gmail.com", new Address("Æblevej", "1", "Æbleby", "1000", "FrugtKomune"), true, "Admin");
        member.Id = 1;
        #endregion

        #region Act 
        clubEvent.AddRegistration(member);
        int lengthBefore = clubEvent.Registrations.Count;
        clubEvent.DeleteRegistration(1);
        int lengthAfter = clubEvent.Registrations.Count;
        #endregion

        #region Assert
        Assert.AreEqual(lengthBefore - 1, lengthAfter);
        #endregion
    }

}


