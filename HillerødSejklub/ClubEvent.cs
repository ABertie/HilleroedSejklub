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

    public ClubEventRegistration GetRegistration(int id)
    {
        if (Registration[id] != null)
        {
            return Registration[id];
        }
        throw new Exception("The Club Event Resitration you are trying to find does not exict");
    }

    public ClubEventRegistration UpdateRegistration(int id, ClubEventRegistration newClubEventRegistration)
    {
        if (Registration[id] != null) 
        {
            Registration[id] = newClubEventRegistration;
            return newClubEventRegistration;
        }
        throw new Exception("The Club Event Registration you are trying to update does not exict");
    }

    public ClubEventRegistration DeleteRegistration(int id)
    {
        if (Registration[id] != null)
        {
            ClubEventRegistration clubEventRegistration = Registration[id];
            Registration.Remove(clubEventRegistration);
            return clubEventRegistration;
        }
        throw new Exception("The Club Event Registration you are trying to delete does not exict");
    }

    public override string ToString()
    {
        return $$"""
                ClubEvent: 
                    Event Name: {{EventName}}
                    Event Id No.: {{Id}}
                    Date: {{Date.ToString("HH:mm dd-MMMM-yyyy")}}
                    Place: {{Place}}
                    Description: {{Description}}
              
                """;
    }


}


