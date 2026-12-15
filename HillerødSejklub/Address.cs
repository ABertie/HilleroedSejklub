public class Address
{
    public string _road;
    public string _roadNumber;
    public string _city; 
    public string _postalCode;
    public string _municipality; 

    public string Road
    {
        get { return _road; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Road cannot be empty");
            _road = value; 
        }
    }
    public string RoadNumber
    {
        get { return _roadNumber; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("RoadNumber cannot be empty");
            _roadNumber = value; 

        }
    }

    public string City
    {
        get { return _city; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("City cannot be empty");
            _city = value;
        }
    }

    public string PostalCode
    {
        get { return _postalCode; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("PostalCode cannot be empty");
            _postalCode = value;
        }
    }
      
    public string Municipality 
    {
        get { return _municipality; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Municipality cannot be empty");
            _municipality = value; 
        }
    }

    public Address(string road, string roadNumber, string city, string postalCode, string municipality)
    {
        Road = road;
        RoadNumber = roadNumber;
        City = city;
        PostalCode = postalCode;
        Municipality = municipality; 
    }

    public override string ToString()
    {
        return $$"""
            Adresse: {{RoadNumber}} {{Road}}, {{City}} {{PostalCode}}, {{Municipality}}
            """;
    }

}

