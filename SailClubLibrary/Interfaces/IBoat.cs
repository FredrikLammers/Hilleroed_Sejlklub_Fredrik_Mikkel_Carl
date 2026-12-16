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
        double Hight { get; set; }
        double Length { get; set; }
        double Wide { get; set; }
        double Weight { get; set; }
        int No { get; }
        string Status { get; set; }
        string Destination { get; set; }
        BoatType TheBoatType { get; set; }
        
        #endregion

        #region Method
        abstract string ToString();
        #endregion

    }
}
