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

        private static string mainMenuChoices = "\t1. Vis alle medlemmer\n\t2. Vis alle både\n\t3. Vis alle events\n\t4. Opret medlem\n\t5. Opret båd\n\t6. Lave et event\n\t7. Slet et medlem\n\t8. Selt en båd\n\t9. Slet et event\n\tQ. Afslut\n\nIndtast valg:";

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
                        
                            break;
                    case "6":
                        Console.WriteLine("Valg 6");


                        break;




                }
                theChoice = ReadChoice(mainMenuChoices);


            }




        }









    }
}
