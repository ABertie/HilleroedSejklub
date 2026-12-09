using System.Xml.Linq;

public class ClubEvent
{
    public int Id = 1;
    public string _eventName;
    public DateTime _date;
    public Address Place;
    public string _description;

    public List<ClubEventRegistration> Registration = new List<ClubEventRegistration>();

    public string EventName
    {
        get { return _eventName; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Event Name can not be empty or whiteSpace");
            _eventName = value;
        }
    }

    public string Description
    {
        get { return _description; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("There must be a description of the event you are trying to add");
            _description = value;
        }
    }

    public DateTime Date
    {
        get { return _date; }
        set
        {
            if (value == DateTime.MinValue)
                throw new ArgumentOutOfRangeException("There must be a date for the ClubEvent");
            _date = value;
        }
    } 

    public ClubEvent(string eventName, DateTime date, Address place, string description)
    {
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


