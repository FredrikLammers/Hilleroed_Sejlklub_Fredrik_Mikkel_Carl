using SailClubLibrary.Interfaces;
using SailClubLibrary.Models;
using SailClubLibrary.Services;


Console.WriteLine();

Event evt1 = new Event("21/12/2026 ", 10, "pouls juleforkost");
Event evt2 = new Event("31/10/2027", 19, "Halloween fest");
Event evt3 = new Event("30/2/2027", 7, "påskefrokost");
Event evt4 = new Event("30/9/2027", 7, "sommerfest");


EventRepository eventRepository = new EventRepository();

eventRepository.AddEvent(evt1);
eventRepository.AddEvent(evt2);
eventRepository.AddEvent(evt3);
eventRepository.AddEvent(evt4);

eventRepository.PrintAllEvent();
Console.WriteLine();

//eventRepository.RemoveEvent("31/10/2027");
//eventRepository.RemoveEvent(evt1.Date);

eventRepository.PrintAllEvent();
Console.WriteLine();

Console.WriteLine();
Console.WriteLine("---------------------------");

Member mb1 = new Member("palle","67676767","torshøj vej 17",1961,MemberRole.Formand);
Member mb2 = new Member("jesper", "12121", "sydkøsten 21", 1965, MemberRole.Kasserer);
Member mb3 = new Member("jan", "171717", "", 1967, MemberRole.Member);

MemberRepository memberRepository = new MemberRepository();

memberRepository.AddMember(mb1);
memberRepository.AddMember(mb2);

memberRepository.PrintAllMembers();
Console.WriteLine();

memberRepository.RemoveMember(mb2.Adress);

memberRepository.PrintAllMembers();
Console.WriteLine();

Console.WriteLine();
Console.WriteLine("---------------------------");

Registration rg1 = new Registration(evt3, mb1, "palle");
Registration rg2 = new Registration(evt4, mb3, "god fest");

RegistrationRepository registrationRepository = new RegistrationRepository();

registrationRepository.AddRegistration(rg1);

registrationRepository.PrintAll();
Console.WriteLine();


