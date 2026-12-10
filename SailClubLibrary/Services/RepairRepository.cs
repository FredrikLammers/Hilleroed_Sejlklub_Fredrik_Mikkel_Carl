using SailClubLibrary.Data;
using SailClubLibrary.Interfaces;
using SailClubLibrary.Models;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace SailClubLibrary.Services
{
    public class RepairRepository
    {

        #region Instant Field
        private Dictionary<int,Repair> _repairs;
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
                repair.Boat.Status = "Til reparation";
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
                Console.WriteLine($"{r.No} * {r.Boat.Name} - {r.Description} | Pris: {r.CalculateRepairPirce()}kr |");
                Console.WriteLine();
            }
        }

        public Repair BoatFixedByNo(int repairNo) // Metode der siger at båden er fixet.
        {
            Repair returnRepair = SearchRepair(repairNo);
            returnRepair.Fixed = true;
            returnRepair.Description = "I haven";
            return returnRepair;
        }

        // Metode der siger hvilke dele af båden er fixet.


        #endregion

    }
}
