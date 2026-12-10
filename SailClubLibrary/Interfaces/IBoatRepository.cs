using SailClubLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Interfaces
{
    public interface IBoatRepository
    {

        #region Properties
        int Count { get; }
        #endregion

        #region Method
        void AddBoat(IBoat boat);

        void RemoveBoat(int no);

        IBoat GetBoatByNo(int no);

        List<IBoat> ListOfChoosenBoatType(BoatType boatType);

        IBoat CurretBoatStatus(int no);

        void BoatOverview();

        void PrintBoatByType(string type,BoatType boatType);
        #endregion

    }
}
