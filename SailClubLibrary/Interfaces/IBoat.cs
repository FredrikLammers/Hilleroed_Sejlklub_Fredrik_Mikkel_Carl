using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Interfaces
{
    public interface IBoat
    {
        string Name { get; set; }
        string Model { get; set; }

        int BuildYear { get; set; }
        int Hight { get; set; }
        int Length { get; set; }
        int Wide { get; set; }
        string MotorDescription { get; set; }
        int No { get; }

        string ToString();

    }
}
