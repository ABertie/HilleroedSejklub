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

    public class Measurement
    {
        public int Length { get; set; }
        public int Width { get; set; }
        public int Weight { get; set; }

        Measurement(int length, int width, int weight)
        {
            Length = length;
            Width = width;
            Weight = weight;
        }

        public override string ToString()
        {
            return $$"""
                    Length: {{Length}}
                    Width: {{Width}}
                    Weight: {{Weight}}
                """;
        }
    }
}
