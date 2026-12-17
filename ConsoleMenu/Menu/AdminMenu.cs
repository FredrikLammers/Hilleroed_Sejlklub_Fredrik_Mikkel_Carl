using SailClubLibrary.Exceptions;
using SailClubLibrary.Interfaces;
using SailClubLibrary.Models;
using SailClubLibrary.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Net.NetworkInformation;
using System.Text;

namespace ConsoleMenu.Menu
{
    public class AdminMenu
    {
        private static string mainMenuChoices = "\t1. Vis alle medlemmer\n\t2. Vis alle både og bookinger\n\t3. Vis alle events\n\t4. Opret medlem\n\t5. Opret båd\n\t6. Lave et event\n\t7. Slet et medlem\n\t8. Slet en båd\n\t9. Slet et event\n\t10. Book en båd\n\t11. Tilmelde sig til et event\n\t12. Send båd til reparation\n\t13. Slet en booking\n\tQ. Afslut\n\nIndtast valg:";


        private BoatRepository _boatRepository = new BoatRepository();
        private MemberRepository _memberRepository = new MemberRepository();
        private RepairRepository _repairRepository = new RepairRepository();
        private BookingRepository _bookingRepository = new BookingRepository();
        private EventRepository _eventRepository = new EventRepository();
        private RegistrationRepository _registrationRepository = new RegistrationRepository();
        private static string ReadChoice(string choices)
        {
            Console.Clear();
            Console.Write(choices);
            string choice = Console.ReadLine();
            Console.Clear();
            return choice.ToLower();
        }

        public void ShowAdminMenu()
        {
            string theChoice = ReadChoice(mainMenuChoices);
            while (theChoice != "q")
            {
                switch (theChoice)
                {
                    case "1":
                        Console.WriteLine("Valg 1");
                        _memberRepository.MemberList();
                        Console.ReadLine();
                        break;
                    case "2":
                        Console.WriteLine("Valg 2");
                        Console.WriteLine();
                        _boatRepository.BoatOverview();
                        Console.WriteLine();
                        Console.WriteLine("--------------- Visning af booked både ----------------");
                        _bookingRepository.PrintAllBooking();
                        Console.WriteLine("-------------------------------------------------------");
                        Console.ReadLine();
                        break;
                    case "3":
                        Console.WriteLine("Valg 3");
                        _eventRepository.PrintAllEvent();
                        Console.WriteLine();
                        Console.WriteLine("----------- Visning af tilmeldte medlemmer ------------");
                        _registrationRepository.PrintAll();
                        Console.WriteLine("-------------------------------------------------------");
                        Console.ReadLine();
                        break;
                    case "4":
                        Console.WriteLine("Valg 4");
                        Console.WriteLine("Indsæt navn:");
                        string mNavn = Console.ReadLine();
                        Console.WriteLine("Indsæt mobil nr:");
                        string mMobil = Console.ReadLine();
                        Console.WriteLine("Indsæt adresse:");
                        string mAdresse = Console.ReadLine();
                        Console.WriteLine("Indsæt Fødsel År");
                        int mFødselsÅr = int.Parse(Console.ReadLine());
                        Console.WriteLine("er du en del a bestyrelsen y/n");
                        string mCommittee = Console.ReadLine().ToLower();
                        bool mIsCommittee = (mCommittee[0] == 'y') ? true : false;
                        if (mIsCommittee == true)
                        {
                            Console.WriteLine("indsæt bestyrelsens rolle: 1.Formand  2.Næstformand  3.Kasserer  4.Sekretær");
                            int cType = int.Parse(Console.ReadLine());
                            MemberRole roleType;
                            if(cType == 1)
                            {
                                roleType = MemberRole.Formand;
                            }
                            else if(cType == 2)
                            {
                                roleType = MemberRole.Næstformand;
                            }
                            else if (cType == 3)
                            {
                                roleType = MemberRole.Kasserer;
                            }
                            else
                            {
                                roleType = MemberRole.Sekretær;
                            }
                            IMember newMember = new Committee(mNavn, mMobil, mAdresse, mFødselsÅr, mIsCommittee, roleType);
                            _memberRepository.AddMember(newMember);
                        }
                        else
                        {
                            MemberRole roleType = MemberRole.Member;
                            IMember newMember = new Member(mNavn, mMobil, mAdresse, mFødselsÅr, roleType);
                            _memberRepository.AddMember(newMember);
                        }
                        break;
                    case "5":
                        Console.WriteLine("Valg 5");
                        Console.WriteLine("Indsæt bådens navn");
                        string bName = Console.ReadLine();
                        Console.WriteLine("Indsæt bådens type:  1. Motorbåd (Rib)      2. Laser-jolle     3. Feva     4. Optimistjolle     5. Wayfarer     6. Snipe");
                        int btype = int.Parse(Console.ReadLine());
                        Console.WriteLine("Indsæt bådens model");
                        string bModel = Console.ReadLine();
                        Console.WriteLine("Indsæt bådens højte, i meter");
                        double bHight = double.Parse(Console.ReadLine());
                        Console.WriteLine("Indsæt bådens længte, i meter");
                        double bLength = double.Parse(Console.ReadLine());
                        Console.WriteLine("Indsæt bådens bredde, i meter");
                        double bWide = double.Parse(Console.ReadLine());
                        Console.WriteLine("Indsæt bådens vægt, i kg");
                        double bWeight = double.Parse(Console.ReadLine());
                        Console.WriteLine("Indsæt bådens bygge år");
                        int bBuildYear = int.Parse(Console.ReadLine());
                        BoatType theBoatType;
                        if (btype == 1)
                        {
                            theBoatType = BoatType.RIB;
                            Console.WriteLine("Indsæt bådens oplysninger om motoren");
                            string bMotorDescription = Console.ReadLine();
                            Console.WriteLine("Hvilken brandsotf køre motoren på:   1. Benzin   2. Diesel   3. El");
                            int bFueltype = int.Parse(Console.ReadLine());
                            string bFuel = "";
                            if (bFueltype == 1) { bFuel = "Benzin"; }
                            if (bFueltype == 2) { bFuel = "Diesel"; }
                            if (bFueltype == 3) { bFuel = "El"; }
                            IBoat newBoat = new MotorBoat(bName, bModel, bBuildYear, bHight, bLength, bWide, bWeight, theBoatType, bMotorDescription, bFuel);
                            _boatRepository.AddBoat(newBoat);
                        }
                        if (btype == 2)
                        {
                            Console.WriteLine("Indsæt bådens sejlnummer");
                            int sailNo = int.Parse(Console.ReadLine());
                            bHight = 5.37;
                            bLength = 4.23;
                            bWide = 1.37;
                            bWeight = 59;
                            theBoatType = BoatType.LASERJOLLE;
                            IBoat newBoat = new SailBoat(bName, bModel, bBuildYear, bHight, bLength, bWide, bWeight, theBoatType,sailNo);
                            _boatRepository.AddBoat(newBoat);
                        }
                        if (btype == 3)
                        {

                            theBoatType = BoatType.FEVA;
                            Console.WriteLine("Indsæt bådens sejlnummer");
                            int sailNo = int.Parse(Console.ReadLine());
                            IBoat newBoat = new SailBoat(bName, bModel, bBuildYear, bHight, bLength, bWide, bWeight, theBoatType, sailNo);
                            _boatRepository.AddBoat(newBoat);
                        }
                        if (btype == 4)
                        {
                            theBoatType = BoatType.OPTIMISTJOLLE;
                            Console.WriteLine("Indsæt bådens sejlnummer");
                            int sailNo = int.Parse(Console.ReadLine());
                            IBoat newBoat = new SailBoat(bName, bModel, bBuildYear, bHight, bLength, bWide, bWeight, theBoatType, sailNo);
                            _boatRepository.AddBoat(newBoat);
                        }
                        if (btype == 5)
                        {
                            theBoatType = BoatType.WAYFARER;
                            Console.WriteLine("Indsæt bådens sejlnummer");
                            int sailNo = int.Parse(Console.ReadLine());
                            IBoat newBoat = new SailBoat(bName, bModel, bBuildYear, bHight, bLength, bWide, bWeight, theBoatType, sailNo);
                            _boatRepository.AddBoat(newBoat);
                        }
                        if (btype == 6)
                        {
                            theBoatType = BoatType.SNIPE;
                            Console.WriteLine("Indsæt bådens sejlnummer");
                            int sailNo = int.Parse(Console.ReadLine());
                            IBoat newBoat = new SailBoat(bName, bModel, bBuildYear, bHight, bLength, bWide, bWeight, theBoatType, sailNo);
                            _boatRepository.AddBoat(newBoat);
                        }
                            break;
                    case "6":
                        Console.WriteLine("Valg 6");
                        Console.WriteLine("indtast event dato");
                        string eDate = Console.ReadLine().ToLower();
                        Console.WriteLine("indtast maks antal deltagere");
                        int eMaxParticipants = int.Parse(Console.ReadLine());
                        Console.WriteLine("indtast beskrivelse");
                        string eDescription = Console.ReadLine();
                        IEvent newEvent = new Event(eDate, eMaxParticipants, eDescription);
                        _eventRepository.AddEvent(newEvent);
                        break;
                    case "7":
                        Console.WriteLine("Valg 7");
                        Console.WriteLine("---Visning-af-medlemmer---");
                        _memberRepository.MemberList();
                        Console.WriteLine("--------------------------");
                        Console.WriteLine("Indtast medlemmets Tlf.Nr for at slette dem");
                        string rMobil = Console.ReadLine().ToLower();
                        _memberRepository.RemoveMember(rMobil);
                        Console.WriteLine();
                        Console.WriteLine("Medlem blev slettet");
                        Console.ReadLine();

                        break;
                    case "8":
                        Console.WriteLine("----- Visning af både -----");
                        _boatRepository.BoatOverview();
                        Console.WriteLine("---------------------------");
                        Console.WriteLine("Indtast bådens nummer for at seltte den");
                        int rBoat = int.Parse(Console.ReadLine());
                        _boatRepository.RemoveBoat(rBoat);
                        Console.WriteLine();
                        Console.WriteLine("Båden er nu slettet");
                        Console.WriteLine();
                        break;
                    case "9":
                        Console.WriteLine("----- Visning af Events -----");
                        _eventRepository.PrintAllEvent();
                        Console.WriteLine("-----------------------------");
                        Console.WriteLine("Insæt events nummer for at slette den");
                        int date = int.Parse(Console.ReadLine());
                        _eventRepository.RemoveEvent(date);
                        Console.WriteLine();
                        Console.WriteLine("Event er nu slette");
                        Console.WriteLine();
                        break;
                    case "10":
                        _boatRepository.BoatOverview();
                        Console.WriteLine();
                        Console.WriteLine("--------------- Visning af booked både ----------------");
                        _bookingRepository.PrintAllBooking();
                        Console.WriteLine("-------------------------------------------------------");
                        Console.WriteLine("Indtast bådens nummer for at seltte den");
                        int bBoat = int.Parse(Console.ReadLine());
                        Boat bookedBoat = (Boat)_boatRepository.GetBoatByNo(bBoat);
                        Console.WriteLine("Indtast tlf nummer");
                        string bTLF = Console.ReadLine();
                        Member bookedMember = (Member)_memberRepository.GetMemberByMobile(bTLF);
                        Console.WriteLine("Hvor skal du sejle hen?");
                        string bookingDestination = Console.ReadLine();
                        bookedBoat.Status = "Booked";
                        try
                        {
                            IBooking newBooking = new Booking(bookedMember, bookedBoat, DateTime.Now, DateTime.Now.AddHours(2), true, bookingDestination);
                            _bookingRepository.AddBooking(newBooking);
                        }
                        catch (BookingTimeInAnotherBooking ex)
                        {
                            Console.WriteLine($"Fejl: " + ex.Message);
                            Console.ReadLine();
                        }
                        break;
                    case "11":
                        Console.WriteLine("-------Visning af events-------");
                        _eventRepository.PrintAllEvent();
                        Console.WriteLine("-------------------------------");
                        Console.WriteLine("-------Visning af medlemmer-------");
                        _memberRepository.MemberList();
                        Console.WriteLine("-------------------------------");
                        Console.WriteLine("indtast event nummer");
                        int rEventNr = int.Parse(Console.ReadLine());
                        Event regEvent = (Event)_eventRepository.GetEventbynumber(rEventNr);
                        Console.WriteLine("indtast medlemmer mobil nummer");
                        string regMobil = Console.ReadLine().ToLower();
                        Member regMember = (Member)_memberRepository.GetMemberByMobile(regMobil);
                        Console.WriteLine("indtast kommentar eller lad det forblive blankt");
                        string regComment = Console.ReadLine().ToLower();
                        IRegistration newRegistration = new Registration(regEvent, regMember, regComment);
                        _registrationRepository.AddRegistration(newRegistration);
                        Console.WriteLine("tilmelding lavet");
                        Console.ReadLine();
                        break;
                    case "12":
                        Console.WriteLine("----- Visning af både -----");
                        _boatRepository.BoatOverview();
                        Console.WriteLine("---------------------------");
                        Console.WriteLine();
                        Console.WriteLine("Indsæt bådens nummer der skal til rerapation");
                        int boatNo = int.Parse(Console.ReadLine());
                        Boat RBoat = (Boat)_boatRepository.GetBoatByNo(boatNo);
                        Console.WriteLine("Hvor mange thing på båden er i stykker?");
                        string rDescription = Console.ReadLine();
                        int rPrice = 0;
                        Repair newRepair = new Repair(RBoat, rDescription, rPrice);
                        _repairRepository.AddRepair(newRepair);
                        break;
                    case "13":
                        Console.WriteLine("--------------- Visning af booked både ----------------");
                        _bookingRepository.PrintAllBooking();
                        Console.WriteLine("-------------------------------------------------------");
                        Console.WriteLine("Indsæt bookings nummer");
                        int bNo = int.Parse(Console.ReadLine());
                        try
                        {
                            Booking bookingToBeRemoved = _bookingRepository.GetBookingByNo(bNo);
                            if (bookingToBeRemoved != null)
                            {
                                bookingToBeRemoved.Boat.Status = "I havnen ";
                                _bookingRepository.DeleteBooking(bookingToBeRemoved.No);
                                Console.WriteLine();
                                Console.WriteLine("Booking er nu slette");
                                Console.ReadLine();
                            }
                            else
                            {
                                Console.WriteLine("Det ønsket booking nummer findes ikke");
                                Console.ReadLine(); //
                            }

                        }
                        catch (DeleteNonExistingBooking ex)
                        {
                            Console.WriteLine($"Fejl: " + ex.Message);
                            Console.ReadLine();
                        }
                        
                        break;


                }
                theChoice = ReadChoice(mainMenuChoices);


            }




        }









    }
}
