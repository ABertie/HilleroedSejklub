namespace HillerødSejklubLib.Models
{
    public abstract class Service
    {
        #region Instance fields
        private DateTime _dateOfService;
        private string _provider;
        private Address _location;
        #endregion

        #region Properties
        public int Id { get; set; }
        public DateTime DateOfService
        {
            get { return _dateOfService; }
            set
            {
                if (value == DateTime.MinValue)
                    throw new ArgumentOutOfRangeException($"Date of service {value} is invalid!");
                _dateOfService = value;
            }
        }
        public string Provider
        {
            get { return _provider; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Provider can not be null or white space!");
                _provider = value;
            }
        }
        public Address Location
        {
            get { return _location; }
            set
            {
                ArgumentNullException.ThrowIfNull(value);
                _location = value;
            }
        }
        #endregion

        public Service(DateTime dateOfService, string provider, Address location)
        {
            DateOfService = dateOfService;
            Provider = provider;
            Location = location;
        }
    }

    public class Repaire : Service
    {
        #region Instance fields
        private string _whatsBroken;
        private DateTime _dateOfDiscovery;
        #endregion

        #region Properties
        public string WhatsBroken
        {
            get { return _whatsBroken; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Whats broken can not be null or white space!");
                _whatsBroken = value;
            }
        }
        public DateTime DateOfDiscovery
        {
            get { return _dateOfDiscovery; }
            set
            {
                if (value == DateTime.MinValue)
                    throw new ArgumentOutOfRangeException($"Date of discovery {value} is invalid!");
                _dateOfDiscovery = value;
            }
        }
        #endregion

        public Repaire(string whatsBroken,DateTime dateOfDiscovery, DateTime dateOfService, string provider, Address location) 
            : base(dateOfService, provider, location)
        {
            WhatsBroken = whatsBroken;
            DateOfDiscovery = dateOfDiscovery;
        }

        public override string ToString()
        {
            return $$"""
                Whats broken: {{WhatsBroken}}
                Date of discovery: {{DateOfDiscovery:yyyy-MM-dd HH:mm}}
                Date of service: {{DateOfService:yyyy-MM-dd HH:mm}}
                Provider: {{Provider}}
                """;
        }
    }
    public class Maintenance : Service
    {
        private string _needOpkeep;
        public string NeedOpkeep
        {
            get { return _needOpkeep; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Need opkeep can not be null or white space!");
                _needOpkeep = value;
            }
        }

        public Maintenance(string needOpkeep, DateTime dateOfService, string provider, Address location) 
            : base(dateOfService, provider, location)
        {
            ArgumentNullException.ThrowIfNullOrWhiteSpace(needOpkeep);

            NeedOpkeep = needOpkeep;
        }

        public override string ToString()
        {
            return $$"""
                Whats broken: {{NeedOpkeep}}
                Date of service: {{DateOfService:yyyy-MM-dd HH:mm}}
                Provider: {{Provider}}
                """;
        }
    }
}
