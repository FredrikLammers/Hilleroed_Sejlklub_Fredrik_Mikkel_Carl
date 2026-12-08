using SailClubLibrary.Interfaces;
using SailClubLibrary.Services;
using SailClubLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleMenu.Menu
{
    public class AdminMenu
    {

        private static string mainMenuChoices = "\t1. Vis alle medlemmer\n\t2. Vis alle både\n\t3. Vis alle events\n\t4. Opret medlem\n\t5. Opret båd\n\t6. Lave et event\n\t7. Slet et medlem\n\t8. Book en båd \n\tQ. Afslut\n\nIndtast valg:";

        private BoatRepository _boatRepository = new BoatRepository();
        private MemberRepository _memberRepository = new MemberRepository();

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
                        _memberRepository.PrintAllMembers();
                        Console.ReadLine();
                        break;
                    case "2":
                        Console.WriteLine("Valg 2");
                        _boatRepository.BoatMenu();
                        Console.ReadLine();
                        break;
                    case "3":
                        Console.WriteLine("Valg 3");


                        break;
                    case "4":
                        Console.WriteLine("Valg 4");
                        Console.WriteLine("Indlæs navn:");
                        string mNavn = Console.ReadLine();
                        Console.WriteLine("Indlæs mobil nr:");
                        string mMobil = Console.ReadLine();
                        Console.WriteLine("Indlæs adresse:");
                        string mAdresse = Console.ReadLine();
                        Console.WriteLine("Indlæs Fødsel År");
                        int mFødselsÅr = int.Parse(Console.ReadLine());
                        Console.WriteLine("er du en del a bestyrelsen y/n");
                        string mCommittee = Console.ReadLine().ToLower();
                        bool mIsCommittee = (mCommittee[0] == 'y') ? true : false;
                        if (mIsCommittee == true)
                        {
                            IMember newMember = new Committee(mNavn, mMobil, mAdresse, mFødselsÅr, mIsCommittee);
                            _memberRepository.AddMember(newMember);
                        }
                        else
                        {
                            IMember newMember = new Member(mNavn, mMobil, mAdresse, mFødselsÅr);
                            _memberRepository.AddMember(newMember);
                        }
                        break;
                    case "5":
                        Console.WriteLine("Valg 5");
                        Console.WriteLine("Indsæt bådens navn");
                        string bName = Console.ReadLine();
                        Console.WriteLine("Indsæt bådens type:  1. Motorbåd      2. Sejlbåd      3. Jolle");
                        int btype = int.Parse(Console.ReadLine());
                        BoatType theBoatType;
                        if (btype == 1)
                        {
                            theBoatType = BoatType.MOTORBÅD;
                        }
                        if (btype == 2)
                        {
                            theBoatType = BoatType.SEJLBÅD;
                        }
                        else
                        {
                            theBoatType = BoatType.JOLLE;
                        }
                        Console.WriteLine("Indsæt bådens model");
                        string bModel = Console.ReadLine();
                        Console.WriteLine("Indsæt bådens bygge år");
                        int bBuildYear = int.Parse(Console.ReadLine());
                        Console.WriteLine("Indsæt bådens oplysninger om motoren");
                        string bMotorDescription = Console.ReadLine(); 
                        Console.WriteLine("Indsæt bådens højte, i meter");
                        double bHight = double.Parse(Console.ReadLine());
                        Console.WriteLine("Indsæt bådens længte, i meter");
                        double bLength = double.Parse(Console.ReadLine());
                        Console.WriteLine("Indsæt bådens bredde, i meter");
                        double bWide = double.Parse(Console.ReadLine());
                        Console.WriteLine("Indsæt bådens vægt, i kg");
                        double bWeight = double.Parse(Console.ReadLine());
                        IBoat newBoat = new Boat(bName, bModel, bBuildYear, bHight, bLength, bWide, bWeight, bMotorDescription, "I havnen",theBoatType);
                        _boatRepository.AddBoat(newBoat);
                        break;
                    case "6":
                        Console.WriteLine("Valg 6");


                        break;
                    case "7":
                        Console.WriteLine("Valg 7");
                        Console.WriteLine("Indsæt medlems Mobil Nr");
                        string rMobil = Console.ReadLine().ToLower();
                        _memberRepository.RemoveMember(rMobil);
                        Console.WriteLine();
                        Console.WriteLine("Medlem blev slettet");
                        Console.ReadLine();

                        break;



                }
                theChoice = ReadChoice(mainMenuChoices);


            }




        }









    }
}
