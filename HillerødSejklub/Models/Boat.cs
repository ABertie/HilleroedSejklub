namespace HillerødSejklubLib.Models
{
    public class Boat
    {
        #region Instance fields
        private int NextId = 1;
        private string _name, _type, _model, _engine;
        private DateOnly _manufactureDate;
        private double _length, _width, _weight;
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
                _type = value;
            }
        }

        public string Model
        {
            get { return _model; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Model can not be null or white space!");
                _model = value;
            }
        }

        public string Engine
        {
            get { return _engine; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Engine can not be null or white space!");
                _engine = value;
            }
        }

        public DateOnly ManufactureDate
        {
            get { return _manufactureDate; }
            set
            {
                if (value == DateOnly.MinValue)
                    throw new ArgumentOutOfRangeException($"Manufacture date {value} is invalid!");
                if (value > DateOnly.FromDateTime(DateTime.Now))
                    throw new ArgumentOutOfRangeException($"Manufacture date {value} cannot be in the future!");
                _manufactureDate = value;
            }
        }

        public double Length
        {
            get { return _length; }
            set
            {
                if (value == 0)
                {
                    throw new ArgumentOutOfRangeException($"Length {value} cannot be 0!");
                }
                if (double.IsNegative(value))
                    throw new ArgumentOutOfRangeException($"Length {value} cannot be negative!");
                _length = value;
            }
        }

        public double Width
        {
            get { return _width; }
            set
            {
                if (value == 0)
                {
                    throw new ArgumentOutOfRangeException($"Width {value} cannot be 0!");
                }
                if (double.IsNegative(value))
                    throw new ArgumentOutOfRangeException($"Width {value} cannot be negative!");
                _width = value;
            }
        }

        public double Weight
        {
            get { return _weight; }
            set
            {
                if (value == 0)
                {
                    throw new ArgumentOutOfRangeException($"Weight {value} cannot be 0!");
                }
                if (double.IsNegative(value))
                    throw new ArgumentOutOfRangeException($"Weight {value} cannot be negative!");
                _weight = value;
            }
        }

        private Dictionary<int, Service> ServiceLog = [];
        #endregion

        #region Constructor
        public Boat(string name, string type, string model, string engine, DateOnly manufactureDate, double length, double width, double weight)
        {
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
            service.Id = NextId++;
            ServiceLog.Add(service.Id, service);
            return service;
        }

        public Service GetService(int id)
        {
            if (ServiceLog.ContainsKey(id))
                return ServiceLog[id];

            throw new Exception("The service with is not found.");
        }

        public List<Service> GetAllService()
        {
            return [.. ServiceLog.Values];
        }

        public List<Service> GetFutereService()
        {
            List<Service> list = [.. ServiceLog.Values];
            //foreach (Service service in ServiceLog.Values)
            //    if (service.DateOfService.Date > DateTime.Now)
            //        list.Add(service);

            return list.FindAll(s => s.DateOfService.Date > DateTime.Now);
        }

        public List<Service> GetPastService()
        {
            List<Service> list = [.. ServiceLog.Values];
            //foreach (Service service in ServiceLog)
            //    if (service.DateOfService.Date <= DateTime.Now)
            //        list.Add(service);

            return list.FindAll(s => s.DateOfService.Date <= DateTime.Now);
        }

        public Service UpdateService(int id, Service newService)
        {
            if (ServiceLog.ContainsKey(id))
            {
                newService.Id = id;
                return ServiceLog[id] = newService;
            }

            throw new Exception($"The service with id {id} is not found.");
        }

        public Service DeleteService(int id)
        {
            if (ServiceLog.ContainsKey(id))
            {
                Service service = ServiceLog[id];
                ServiceLog.Remove(id);
                return service;
            }

            throw new Exception($"The service with id {id} is not found.");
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
