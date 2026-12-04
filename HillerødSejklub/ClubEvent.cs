using System.Xml.Linq;

public class ClubEvent
{
    public int Id = 1;
    public string EventName;
    public DateTime Date;
    public Address Place;
    public string Description;

    public List<ClubEventRegistration> Registration = new List<ClubEventRegistration>();

    public ClubEvent(string eventName, DateTime date, Address place, string description)
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(eventName);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(description);


        EventName = eventName;
        Date = date;
        Place = place;
        Description = description; 
    }

    public ClubEventRegistration AddRegistration(Member member)
    {
        ClubEventRegistration newRegistration = new(member, Id, EventName);
        Registration.Add(newRegistration);
        return newRegistration;
    }






}


