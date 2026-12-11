namespace HillerødSejklubLib
{
    public abstract class Service
    {
        public int Id { get; set; }
        public DateTime DateOfService;
        public string Provider;
        public Address Location;

        public Service(DateTime dateOfService, string provider, Address location)
        {
            ArgumentNullException.ThrowIfNullOrWhiteSpace(provider);
            if (dateOfService == DateTime.MinValue)
                throw new ArgumentNullException($"Date of service {dateOfService} is invalid!");

            DateOfService = dateOfService;
            Provider = provider;
            Location = location;
        }
    }

    public class Repaire : Service
    {
        public string WhatsBroken;
        public DateTime DateOfDiscovery;

        public Repaire(string whatsBroken,DateTime dateOfDiscovery, DateTime dateOfService, string provider, Address location) 
            : base(dateOfService, provider, location)
        {
            ArgumentNullException.ThrowIfNullOrWhiteSpace(whatsBroken);
            if (dateOfDiscovery == DateTime.MinValue)
                throw new ArgumentNullException($"Date of Discovery {dateOfDiscovery} is invalid!");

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
        public string NeedOpkeep;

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
