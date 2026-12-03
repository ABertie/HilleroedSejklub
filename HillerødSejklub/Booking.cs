namespace HillerødSejklubLib
{
    public class Booking
    {
        public int Id { get; set; }
        //public Boat Boat { get; set; }
        //public Address Location { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        //public string Member Renter { get; set; }

        public Booking(int id, Address location, DateTime startDate, DateTime endDate, Member renter)
        {
            Id = id;
            //Boat = boat;
            //Location = location;
            StartDate = startDate;
            EndDate = endDate;
            //Renter = renter;
        }

        public override string ToString()
        {
            return $"Id : {Id}"; // lav færdige senere
     
        
        }



    }
}
