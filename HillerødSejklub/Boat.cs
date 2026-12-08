namespace HillerødSejklubLib
{
    public class Boat
    {
        public int Id;
        public string Name, Type, Model, Engine;
        private DateTime ManufactureDate;
        public int Length, Width, Weight;
        public List<Service> ServiceLog = [];

        public Boat(string name, string type, string model, string engine, DateTime manufactureDate, int length, int width, int weight)
        {
            ArgumentNullException.ThrowIfNullOrWhiteSpace(name);
            ArgumentNullException.ThrowIfNullOrWhiteSpace(type);
            ArgumentNullException.ThrowIfNullOrWhiteSpace(model);
            ArgumentNullException.ThrowIfNullOrWhiteSpace(engine);
            if (manufactureDate == DateTime.MinValue)
                throw new ArgumentNullException($"Manufacture date {manufactureDate} is invalid!");
            if (manufactureDate > DateTime.Now)
                throw new ArgumentOutOfRangeException($"Manufacture date {manufactureDate} cannot be in the future!");

            //Id = id; // kan være at dette skal laves om på et tidpunkt
            Name = name;
            Type = type;
            Model = model;
            Engine = engine;
            ManufactureDate = manufactureDate;
            Length = length;
            Width = width;
            Weight = weight;
        }

        public Service AddService(Service service)
        {
            ServiceLog.Add(service);
            return service;
        }

        public Service GetService(int id)
        {
            if (ServiceLog[id] == null)
                throw new Exception("The service with is not found.");

            return ServiceLog[id];
        }

        public List<Service> GetFutere()
        {
            //List<Service> list = [];
            //foreach (Service service in ServiceLog)
            //    if (service.DateOfService.Date > DateTime.Now)
            //        list.Add(service);

            return ServiceLog.FindAll(s => s.DateOfService.Date > DateTime.Now); 
        }

        public List<Service> GetPast()
        {
            //List<Service> list = [];
            //foreach (Service service in ServiceLog)
            //    if (service.DateOfService.Date <= DateTime.Now)
            //        list.Add(service);

            return ServiceLog.FindAll(s => s.DateOfService.Date <= DateTime.Now);
        }

        public Service UpdateService(int id, Service newService)
        {
            if (ServiceLog[id] == null)
                throw new Exception("The service with is not found.");

            return ServiceLog[id] = newService;
        }

        public Service DeleteService(int id)
        {
            if (ServiceLog[id] == null)
                throw new Exception("The service with is not found.");

            Service service = ServiceLog[id];
            ServiceLog.Remove(service);
            return service;
        }

        public override string ToString()
        {
            return $$"""
            Id: {{Id}}
            Name: {{Name}}
            Type: {{Type}}
            Model: {{Model}}
            Engine: {{Engine}}
            Manufacture date: {{ManufactureDate:yyyy MMMM dd}}
            Measurement:
                Length: {{Length}}
                Width: {{Width}}
                Weight: {{Weight}}
            """;
        }
    }
}
