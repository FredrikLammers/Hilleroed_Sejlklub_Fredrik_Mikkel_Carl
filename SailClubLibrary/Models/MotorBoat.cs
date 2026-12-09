using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Models
{
    public class MotorBoat : Boat
    {

        #region Constructor
        public MotorBoat(string name, string model, int buildYear, double hight, double length, double wide, double weight, string status, BoatType boatType, string motorDescription, string fuel) : base(name, model, buildYear, hight, length, wide, weight, status, boatType)
        { 
            MotorDescription = motorDescription;
            Fuel = fuel;
        }
        #endregion

        #region Properties
        public string MotorDescription { get; set; }
        public string Fuel { get; set; }
        #endregion


        #region Method
        public override string ToString()
        {
                return base.ToString() + $", Motoroplysninger: {MotorDescription}, Brandstotf: {Fuel}";
        }
        #endregion

    }
}
