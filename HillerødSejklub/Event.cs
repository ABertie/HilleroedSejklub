using System.Xml.Linq;

public class Event
{
    public int Id = 1;
    public string EventName;
    public DateTime Time;
    public Address Place;
    public string Description;

    public List<EventRegistration> Registration = new List<EventRegistration>();

    public Event(string eventName, DateTime time, Address place, string description)
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(eventName);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(description);


        EventName = eventName;
        Time = time;
        Place = place;
        Description = description; 
    }

    public void AddRegistration(Member member)
    {
        Registration.Add(new EventRegistration();
        return member;
    }

}


}
