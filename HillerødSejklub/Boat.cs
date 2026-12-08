namespace HillerødSejklubLib
{
    public class Boat
    {
        #region Instance fields
        private string _name, _type, _model, _engine;
        private DateTime _manufactureDate;
        private int _length, _width, _weight;
        #endregion

        #region Properties
        public int Id { get; set; }
        public string Name
        {
            get { return _name; }
            set
            {
                //ArgumentNullException.ThrowIfNullOrWhiteSpace(value);
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Name can not be null or white space!");
                _name = value;

            }
        }
        public string Type
        {
            get { return _type; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Type can not be null or white space!");
                _name = value;
            }
        }

        public string Model;
        public string Engine;
        public DateTime ManufactureDate;
        public double Length, Width, Weight;
        public List<Service> ServiceLog = [];
        #endregion

        #region Constructor
        public Boat(string name, string type, string model, string engine, DateTime manufactureDate, double length, double width, double weight)
        {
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
        #endregion

        #region Methods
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
            Manufacture date: {{ManufactureDate:yyyy}}
            Measurement:
                Length: {{Length}}
                Width: {{Width}}
                Weight: {{Weight}}
            """;
        }
        #endregion
    }
}
