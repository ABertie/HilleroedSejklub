namespace HillerødSejklubLib
{
    public class Boat
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Model { get; set; }
        public string Engine { get; set; }
        public int YearOfManufacture { get; set; }
        public int Length { get; set; }
        public int Width { get; set; }
        public int Weight { get; set; }
        public List<Service> ServiceLog = [];

        public Boat(string name, string type, string model, string engine, int yearOfManufacture,int length,int width,int weight)
        {
            //Id = id;
            Name = name;
            Type = type;
            Model = model;
            Engine = engine;
            YearOfManufacture = yearOfManufacture;
            Length = length;
            Width = width;
            Weight = weight;
        }

        public Service AddService(Service service)
        {
            if (ServiceLog.Contains(service)) ServiceLog.Add(service); 
            return service;
        }
        // get futere, past, update og delete mangler

        public override string ToString()
        {
            return $$"""
            Id: {{Id}}
            Name: {{Name}}
            Type: {{Type}}
            Model: {{Model}}
            Engine: {{Engine}}
            Year of manufacture: {{YearOfManufacture}}
            Measurement:
                Length: {{Length}}
                Width: {{Width}}
                Weight: {{Weight}}
            """;
        }
    }
}
