using SailClubLibrary.Interfaces;
using SailClubLibrary.Models;
using SailClubLibrary.Services;

Console.WriteLine("Hello, World!");
IMember m1 = new Member("Kim", "213243", "brevvej 84", 2000, MemberRole.Member);
IMember m2 = new Committee("Tim", "313211", "beesvej 83", 2000, true, MemberRole.Kasserer);
IMemberRepository mRepo = new MemberRepository();
mRepo.AddMember(m1);
mRepo.AddMember(m2);

//mRepo.PrintAllMembers();
//Console.WriteLine("-----");
//mRepo.MemberList();
IEvent e1 = new Event("23/3/2023", 12, "kalkunfest");

Registration r1 = new Registration(e1, m1, "hej min ven");
Registration r2 = new Registration(e1, m2, "hej min ven");

IRegistrationRepository rRepo = new RegistrationRepository();

rRepo.AddRegistration(r1);
rRepo.AddRegistration(r2);


rRepo.PrintAll();
