namespace HillerødSejklub
{
    public class Boat
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Model { get; set; }
        public string EngineDetails { get; set; }
        public int YearOfManufacture { get; set; }
        public Measurement Measurement { get; set; }
        //public List<Service> ServiceLog = [];

        public Boat(int id, string name, string type, string model, string engineDetails, int yearOfManufacture, Measurement measurement)
        {
            Id = id;
            Name = name;
            Type = type;
            Model = model;
            EngineDetails = engineDetails;
            YearOfManufacture = yearOfManufacture;
            Measurement = measurement;
        }

        // Mangler Methods
    }
}
