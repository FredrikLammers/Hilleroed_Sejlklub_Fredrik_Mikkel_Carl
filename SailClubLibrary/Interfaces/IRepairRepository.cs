using SailClubLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Interfaces
{
    public interface IRepairRepository
    {

        #region Method
        void AddRepair(Repair repair);
        Repair? SearchRepair(int repairNo);
        void DeleteRepair(int repairNo);
        void PrintAllRepair();
        Repair FixBoatByNo(int repairNo);
        Repair FixPartOfBoat(int repairNo);
        List<IRepair> ListOfRepairsForBoatNo(int boatNo);
        string IsBoatFixedByNo(int repairNo);
        #endregion

    }
}
