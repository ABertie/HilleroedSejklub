public class Address
{
    public string Road;
    public string RoadNumber;
    public string City;
    public string PostalCode;
    public string Municipality; 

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

