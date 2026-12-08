using SailClubLibrary.Data;
using SailClubLibrary.Interfaces;
using SailClubLibrary.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Services
{
    public class BoatRepository : IBoatRepository
    {

        #region Instant Field
        private List<IBoat> _boatList;
        #endregion

        #region Constructor
        public BoatRepository()
        {
            _boatList = MockData.BoatData;
        }
        #endregion

        #region Properties
        public int Count { get { return _boatList.Count; } }
        #endregion

        #region Method
        public void AddBoat(IBoat menuItem)
        {
            if (GetBoatByNo(menuItem.No) == null)
            {
                _boatList.Add(menuItem);
            }
        }

        public void RemoveBoat(int no)
        {
            IBoat? boatToBeRemoved = GetBoatByNo(no);
            if (boatToBeRemoved != null)
            {
                _boatList.Remove(boatToBeRemoved);
            }

        }

        public IBoat? GetBoatByNo(int no)
        {
            foreach (IBoat b in _boatList)
            {
                if (b.No == no)
                {
                    return b;
                }
            }
            return null;
        }

        public List<IBoat> ListOfChoosenBoatType(BoatType boatType)
        {
            List<IBoat> returnList = new List<IBoat>();
            foreach (IBoat b in _boatList)
            {
                if (b.TheBoatType == boatType)
                {
                    returnList.Add(b);
                }
            }
            return returnList;
        }

        public IBoat CurretBoatStatus(int no)
        {
            IBoat? boat = GetBoatByNo(no);
            if (boat.No != null)
            {
                Console.WriteLine("Hvilken tilstand er båden?");
                string newStatus = Console.ReadLine();
                boat.Status = newStatus;
            }
            return boat;
        }


        public void BoatMenu()
        {
            Console.WriteLine();
            Console.WriteLine("---------- Hillerød Sejlklubs Både ----------");
            PrintBoatByType("Motorbåde",BoatType.MOTORBÅDE);
            PrintBoatByType("Sejlbåde", BoatType.SEJLBÅD);
            PrintBoatByType("Laser-joller", BoatType.LASERJOLLE);
            PrintBoatByType("Feva", BoatType.FEVA);
            PrintBoatByType("Optimistjolle", BoatType.OPTIMISTJOLLE);
            Console.WriteLine("---------------------------------------------");
        }


        public void PrintBoatByType(string type,BoatType boat)
        {
            List<IBoat> list = ListOfChoosenBoatType(boat);
            Console.WriteLine();
            Console.WriteLine($"{type}:");
            Console.WriteLine();
            foreach (Boat b in list)
            {
                Console.WriteLine(b.ToString());
            }
        }




        #endregion

    }
}
