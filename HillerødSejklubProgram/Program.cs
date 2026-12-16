using HillerødSejklubLib.Models;
using HillerødSejklubLib.Repositorys;

BoatRepository boatRepository = new();
Boat boat = boatRepository.Add(new("Grete", "Sejlbåd", "Maxi 77", "Volvo Penta MB-10/100S", new DateOnly(1972, 1, 1), 7.7, 2.5, 2000));
Service servive = boat.AddService(new Maintenance("Antifouling paint", DateTime.Now.AddDays(-30), "Bådservice Aps", new Address("Geminivej", "2", "Greve", "2670", "Greve")));

MemberRepository memberRepository = new();
Address address = new("Æblevej", "1", "Æbleby", "1000", "FrugtKomune");
Member member = memberRepository.Add(new("Fenja", 20, "12345678", "Fena@gmail.com", address, true, "Admin"));

BookingRepository bookingRepository = new();
Booking booking = bookingRepository.Add(boat, address, new DateTime(2026, 12, 10), new DateTime(2026, 12, 15), member);

ClubEventRepository clubEventRepository = new();
ClubEvent clubevent = clubEventRepository.Add(new("JuleFrokost", new DateTime(2026, 12, 12, 17, 30, 0), new Address("Julevej", "1", "Juleby", "1000", "JuleByKomune"), "Julefrokost med underholdning og god mad"));
clubevent.AddRegistration(member);