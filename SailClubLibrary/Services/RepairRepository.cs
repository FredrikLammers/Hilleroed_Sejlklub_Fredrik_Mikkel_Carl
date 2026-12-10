using SailClubLibrary.Data;
using SailClubLibrary.Interfaces;
using SailClubLibrary.Models;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.InteropServices;
using System.Text;

namespace SailClubLibrary.Services
{
    public class RepairRepository : IRepairRepository
    {

        #region Instant Field
        private Dictionary<int,Repair> _repairs;
        private List<IRepair> _repairParts;
        #endregion

        #region Constructor
        public RepairRepository()
        {
            _repairs = new Dictionary<int,Repair>();
            
        }
        #endregion

        #region Method
        public void AddRepair(Repair repair)
        {
            if (SearchRepair(repair.No) == null)
            {
                _repairs.Add(repair.No,repair);
                repair.Boat.Status = "Til reparation ";
            }
        }

        public Repair? SearchRepair(int repairNo)
        {
            if (_repairs.ContainsKey(repairNo))
            {
                return _repairs[repairNo];
            }
            return null;
        }
        public void DeleteRepair(int repairNo)
        {           
            if (_repairs.ContainsKey(repairNo) != null)
            {
                _repairs.Remove(repairNo);
            }
        }

        public void PrintAllRepair()
        {
            foreach (Repair r in _repairs.Values)
            {
                Console.WriteLine($"{r.No} * {r.Boat.No} {r.Boat.Name} - {r.Description}");
                Console.WriteLine();
            }
        }


        //public List<IRepair> IListOfRepairByBoatNo(Repair repair) // Metode : Find alle reparationer fra en bestemt båd
        //{
        //    List<IRepair> returnList = new List<IRepair>();
        //    foreach (IRepair r in _repairs.Values)
        //    {
        //        if (r.Boat.No == repair.Boat.No)
        //        {
        //            returnList.Add(r);
        //        }
        //    }
        //    return returnList;
        //}

        public Repair FixBoatByNo(int repairNo)
        {
            Repair returnRepair = SearchRepair(repairNo);

            returnRepair.Fixed = true;
            returnRepair.Description = "I havnen";

            return returnRepair;
        }

        public Repair FixPartOfBoat(int repairNo)
        {
            Repair returnRepiar = SearchRepair(repairNo);
            returnRepiar.Fixed = true;
            return returnRepiar;
        }

        public string ISBoatFixedByNo(int repairNo) // Metode: tjekker om bestemt båden er fixet , return bool
        {
            Repair returnRepair = SearchRepair(repairNo);
            if (returnRepair.Fixed == true)
            {
                return returnRepair.Description = "Båden er fixet";
            }
            else
            {
                return returnRepair.Description = "Båden er ikke fixet";
            }

        }

        

        

        //




        #endregion

    }
}
