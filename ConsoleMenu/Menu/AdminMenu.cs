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

        private static string mainMenuChoices = "\t1. Vis alle medlemmer\n\t2. Vis alle både\n\t3. Vis alle events\n\t4. Opret medlem\n\t5. Opret båd\n\t6. Lave et event\n\t7. Opret et bestyrelsesmedlem\n\t8. Book en båd \n\tQ. Afslut\n\nIndtast valg:";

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
                            CommitteeRole roleType;
                            if(cType == 1)
                            {
                                roleType = CommitteeRole.Formand;
                            }
                            else if(cType == 2)
                            {
                                roleType = CommitteeRole.Næstformand;
                            }
                            else if (cType == 3)
                            {
                                roleType = CommitteeRole.Kasserer;
                            }
                            else
                            {
                                roleType = CommitteeRole.Sekretær;
                            }
                            IMember newMember = new Committee(mNavn, mMobil, mAdresse, mFødselsÅr, mIsCommittee, roleType);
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
                    case "7":
                        Console.WriteLine("Valg 7");
                        Console.WriteLine("---Visning-af-medlemmer---");
                        _memberRepository.PrintAllMembers();
                        Console.WriteLine("--------------------------");
                        Console.WriteLine("Indtast medlemmets Tlf.Nr for at slette dem");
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
