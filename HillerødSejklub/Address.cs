public class Address
{
    public string _road;
    public string _roadNumber;
    public string _city; 
    public string _postalCode;
    public string Municipality; 

    public string Road
    {
        get { return _road; }
        set
        {
            if ()
        }
    }

    public Address(string road, string roadNumber, string city, string postalCode, string municipality)
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(road);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(roadNumber);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(city);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(postalCode);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(municipality);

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

