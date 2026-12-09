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
        private List<Repair> _repairs;
        #endregion

        #region Constructor
        public RepairRepository()
        {
            _repairs = new List<Repair>();
        }
        #endregion

        #region Method
        public void AddRepair(Repair repair)
        {
            if (SearchRepair(repair.No) == null)
            {
                _repairs.Add(repair);
                repair.Boat.Status = "Til reparation";
            }
        }

        public Repair? SearchRepair(int repairNo)
        {
            foreach (Repair r in _repairs)
            {
                if (r.No == repairNo)
                {
                    return r;
                }
            }
            return null;
        }
        public void DeleteRepair(int repairNo)
        {
            Repair? repairToBeRemoved = SearchRepair(repairNo);
           
            if (repairToBeRemoved != null)
            {
                repairToBeRemoved.Fixed = true;
                _repairs.Remove(repairToBeRemoved);
            }
        }

        public void PrintAllRepair()
        {
            foreach (Repair r in _repairs)
            {
                Console.WriteLine($"{r.No} * {r.Boat.Name} - {r.Description} | Pris: {r.CalculateRepairPirce()}kr |");
                Console.WriteLine();
            }
        }
        #endregion

    }
}
