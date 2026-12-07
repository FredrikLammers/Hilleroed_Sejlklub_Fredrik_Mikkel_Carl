using SailClubLibrary.Models;
using SailClubLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using SailClubLibrary.Data;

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
        public void AddBoat(IBoat boat)
        {
            if (boat.No == null)
            {
                _boatList.Add(boat);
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
                Console.WriteLine("Hvilken til stand er båden?");
                string newStatus = Console.ReadLine();
                boat.Status = newStatus;
            }
            return boat;
        }


        public void BoatMenu()
        {
            Console.WriteLine("---------- Hillerød Sejlklubs Både ----------");
            PrintBoatByType("Motorbåde",BoatType.MOTORBÅD);
            PrintBoatByType("Sejlbøde", BoatType.SEJLBÅD);
            PrintBoatByType("Jolle", BoatType.JOLLE);
            Console.WriteLine("---------------------------------------------");
        }

        public void PrintBoatByType(string type,BoatType boatType)
        {
            List<IBoat> list = ListOfChoosenBoatType(boatType);
            Console.WriteLine();
            Console.WriteLine($"{type}");
            Console.WriteLine();
            foreach (IBoat b in list)
            {
                Console.WriteLine($"{b.No} - Status: {b.Status} - Navn: {b.Name} - Model: {b.Model} - Bygget: {b.BuildYear} - Højte: {b.Hight}, Længte: {b.Length}, Bredde: {b.Wide} - MotorOplysninger: {b.MotorDescription} ");
            }


        }




        #endregion

    }
}
