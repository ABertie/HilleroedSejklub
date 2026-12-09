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
    public void TestClubEventDescrpition()
    {
        string clubEventDescription = "Julefrokost med underholdning og god mad";
        ClubEvent clubEvent = new("Julefrokost", new DateTime(2026, 12, 12, 17, 30, 0), new("Julevej", "1", "Juleby", "1000", "JuleByKomune"), clubEventDescription);

        Assert.AreEqual(clubEventDescription, clubEvent.Description);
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

}


