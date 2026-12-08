namespace HillerødSejklubLib
{
    public abstract class Service
    {
        public DateTime DateOfService;
        public string Provider;
        public Address Location;

        public Service(DateTime dateOfService, string provider, Address location)
        {
            DateOfService = dateOfService;
            Provider = provider;
            Location = location;
        }
    }

    public class Repaire : Service
    {
        public string WhatsBroken;
        public DateTime DateOfDiscovery;

        public Repaire(string whatsBroken,DateTime dateOfDiscovery, DateTime dateOfService, string provider, Address location) : base(dateOfService, provider, location)
        {
            WhatsBroken = whatsBroken;
            DateOfDiscovery = dateOfDiscovery;
        }

        public override string ToString()
        {
            return $$"""
                Whats broken: {{WhatsBroken}}
                Date of discovery: {{DateOfDiscovery}}
                Date of service: {{DateOfService}}
                Provider: {{Provider}}
                """;
        }
    }
    public class Maintenance : Service
    {
        public string NeedOpkeep;

        public Maintenance(string needOpkeep, DateTime dateOfService, string provider, Address location) : base(dateOfService, provider, location)
        {
            NeedOpkeep = needOpkeep;
        }

        public override string ToString()
        {
            return $$"""
                Whats broken: {{NeedOpkeep}}
                Date of service: {{DateOfService}}
                Provider: {{Provider}}
                """;
        }
    }
}
