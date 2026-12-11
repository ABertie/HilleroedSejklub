using System.Xml.Linq;

public class ClubEvent
{
    public int Id { get; set; }
    public string _eventName;
    public DateTime _date;
    public Address _place;
    public string _description;

    public List<ClubEventRegistration> Registrations = new List<ClubEventRegistration>();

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

    public Address Place
    {
        get { return _place; }
        set
        {
            if (value == null)
                throw new ArgumentNullException("Address cannot be null");
            _place = value;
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


    public ClubEvent(string eventName, DateTime date, Address place, string description)
    {
        EventName = eventName;
        Date = date;
        Place = place;
        Description = description;
    }



    public ClubEventRegistration AddRegistration(Member member)
    {
        ClubEventRegistration newRegistration = new(member, Id);
        Registrations.Add(newRegistration);
        return newRegistration;
    }

    public ClubEventRegistration GetRegistrationByMemberId(int memberId)
    {
        foreach (var registration in Registrations) 
        {
            if (registration.Member.Id == memberId)
                return registration;
        }
        throw new Exception("The Club Event Resitration you are trying to find does not exict");
    }

    //public ClubEventRegistration UpdateRegistration(int id, ClubEventRegistration newClubEventRegistration)
    //{
    //    if (Registrations[id] != null)
    //    {
    //        Registrations[id] = newClubEventRegistration;
    //        return newClubEventRegistration;
    //    }
    //    throw new Exception("The Club Event Registration you are trying to update does not exict");
    //}

    public ClubEventRegistration DeleteRegistration(int memberId)
    {
        foreach (var registration in Registrations)
        {
            if (registration.Member.Id == memberId)
            {
                ClubEventRegistration clubEventRegistration = registration;
                Registrations.Remove(clubEventRegistration);
                return clubEventRegistration;
            }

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


