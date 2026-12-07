using SailClubLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Interfaces
{
    public interface IBoat
    {
        #region Properties
        string Name { get; set; }
        string Model { get; set; }
        int BuildYear { get; set; }
        int Hight { get; set; }
        int Length { get; set; }
        int Wide { get; set; }
        string MotorDescription { get; set; }
        int No { get; }
        string Status { get; set; }
        BoatType BoatType { get; set; }
        #endregion

        #region Method
        string ToString();
        #endregion

    }
}
