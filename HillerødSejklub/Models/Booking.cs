namespace HillerødSejklubLib.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public Boat Boat { get; set; }
        public Address Location { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public Member Renter { get; set; }

        public Booking(int id,Boat boat, Address location, DateTime startDate, DateTime endDate, Member renter)
        {
            Id = id;
            Boat = boat;
            Location = location;
            StartDate = startDate;
            EndDate = endDate;
            Renter = renter;

            if (startDate >= endDate)
            {
                throw new ArgumentException($"Start date {startDate} can't be after end date {endDate}.");
            }

           if (id <= 0)
            {
                throw new ArgumentException($"Id {id} must be greater than 0.");
            }

           if (startDate == DateTime.MinValue)
            {
                throw new ArgumentException($"Start date is invalid");
            }

           if (endDate == DateTime.MinValue)
            {
                throw new ArgumentException($"End date is invalid");
            }

        }

        public override string ToString()
        {
            return $"Id : {Id}, Boat : {Boat}, Location : {Location}, Start Date : {StartDate}, End Date : {EndDate}, Renter : {Renter}";      
        }


    }
}
