namespace TestHillerrødSejlklub;

[TestClass]
public class TestClubEventRepository
{
    [TestMethod]
    public void TestClubEventRepositoryGetFutureEvents()
    {
        ClubEventRepository repository = new();
        DateTime.Now.AddDays(-30);

        ClubEvent clubEvent0 = new("Påskefrokost", DateTime.Now.AddDays(-30), new("Julevej", "1", "Juleby", "1000", "JuleByKomune"), "Julefrokost med underholdning og god mad");
        ClubEvent clubEvent1 = new("Julefrokost", DateTime.Now.AddDays(30), new("Julevej", "1", "Juleby", "1000", "JuleByKomune"), "Julefrokost med underholdning og god mad");
        ClubEvent clubEvent2 = new("Påskefrokost", DateTime.Now.AddDays(60), new("Påskevej", "1", "Påskeby", "1000", "PåskeByKomune"), "Påskefrokost med underholdning og god mad");
        repository.Add(clubEvent0);
        repository.Add(clubEvent1);
        repository.Add(clubEvent2);

        Assert.HasCount(2, repository.GetFutureEvents());

    }


    [TestMethod]
    public void TestClubEventRepositoryAdd()
    {
        ClubEventRepository repository = new();
        ClubEvent clubEvent1 = new("Julefrokost", new DateTime(2026, 12, 12, 17, 30, 0), new("Julevej", "1", "Juleby", "1000", "JuleByKomune"), "Julefrokost med underholdning og god mad");
        int lengthBefore = repository.GetAll().Count;
        repository.Add(clubEvent1); 

        int lengthAfter = repository.GetAll().Count;

        Assert.AreEqual(lengthBefore + 1, lengthAfter); 
    }


    [TestMethod]
    public void TestClubEventRepositoryUpdate()
    {
        ClubEventRepository repository = new();
        ClubEvent clubEvent1 = new("Julefrokost", new DateTime(2026, 12, 12, 17, 30, 0), new("Julevej", "1", "Juleby", "1000", "JuleByKomune"), "Julefrokost med underholdning og god mad");
        ClubEvent newClubEvent = new("Julefrokost", new DateTime(2026, 12, 12, 17, 30, 0), new("Julevej", "1", "Juleby", "1000", "JuleByKomune"), "Julefrokost med underholdning i form af live musik og god mad");
        
        repository.Add(clubEvent1);
        Assert.AreSame(clubEvent1, repository.Get(1));
        repository.Update(1, newClubEvent);


        Assert.AreSame(newClubEvent, repository.Get(1));
        Assert.ThrowsExactly<Exception>(() => repository.Update(5, newClubEvent));

    }

    
    [TestMethod]
    public void TestClubEventRepositoryGetAll()
    {
        ClubEventRepository repository = new();
        ClubEvent clubEvent1 = new("Julefrokost", new DateTime(2026, 12, 12, 17, 30, 0), new("Julevej", "1", "Juleby", "1000", "JuleByKomune"), "Julefrokost med underholdning og god mad");
        ClubEvent clubEvent2 = new("Påskefrokost", new DateTime(2027, 04, 04, 17, 30, 0), new("Påskevej", "1", "Påskeby", "1000", "PåskeByKomune"), "Påskefrokost med underholdning og god mad");

        repository.Add(clubEvent1);
        repository.Add(clubEvent2);

        Assert.HasCount(2, repository.GetAll());

    }

    
    [TestMethod]
    public void TestClubEventRepositoryDelete()
    {
        ClubEventRepository repository = new();
        ClubEvent clubEvent1 = new("Julefrokost", new DateTime(2026, 12, 12, 17, 30, 0), new("Julevej", "1", "Juleby", "1000", "JuleByKomune"), "Julefrokost med underholdning og god mad");
        repository.Add(clubEvent1);

        ClubEvent clubEvent2 = new("Påskefrokost", new DateTime(2027, 04, 04, 17, 30, 0), new("Påskevej", "1", "Påskeby", "1000", "PåskeByKomune"), "Påskefrokost med underholdning og god mad");
        repository.Add(clubEvent2);
        int lengthBefore = repository.GetAll().Count;

        repository.Delete(1);
        int lengthAfter = repository.GetAll().Count;

        Assert.AreEqual(lengthBefore - 1, lengthAfter);
        Assert.ThrowsExactly<Exception>(() => repository.Delete(5));
    }


    [TestMethod]
    public void TestClubEventRepositoryGet()
    {
        ClubEventRepository repository = new();
        ClubEvent clubEvent1 = new("Julefrokost", new DateTime(2026, 12, 12, 17, 30, 0), new("Julevej", "1", "Juleby", "1000", "JuleByKomune"), "Julefrokost med underholdning og god mad");
        
        repository.Add(clubEvent1);

        Assert.AreSame(clubEvent1, repository.Get(1));
        Assert.ThrowsExactly<Exception>(() => repository.Get(5)); 
    }
}
