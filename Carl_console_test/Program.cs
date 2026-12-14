using SailClubLibrary.Interfaces;
using SailClubLibrary.Models;
using SailClubLibrary.Services;


Console.WriteLine();

Event evt1 = new Event("21/12/2026 ", 10, "pouls juleforkost");
Event evt2 = new Event("31/10/2027", 19, "Halloween fest");

EventRepository eventRepository = new EventRepository();

eventRepository.AddEvent(evt1);
eventRepository.AddEvent(evt2);

eventRepository.PrintAllEvent();
Console.WriteLine();

eventRepository.RemoveEvent("31/10/2027");
eventRepository.RemoveEvent(evt1.Date);

eventRepository.PrintAllEvent();
Console.WriteLine();



RegistrationRepository registrationRepository = new RegistrationRepository();
MemberRepository memberRepository = new MemberRepository();

//registrationRepository.AddRegistration();



