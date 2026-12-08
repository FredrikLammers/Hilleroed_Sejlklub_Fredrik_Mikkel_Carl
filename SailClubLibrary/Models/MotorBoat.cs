using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Models
{
    public class MotorBoat : Boat
    {

        public MotorBoat(string name, string model, int buildYear, double hight, double length, double wide, double weight, string status, BoatType boatType, string motorDescription, string fuel) : base(name, model, buildYear, hight, length, wide, weight, status, boatType)
        { 
            MotorDescription = motorDescription;
            Fuel = fuel;
        }

        public string MotorDescription { get; set; }
        public string Fuel { get; set; }
        public double Hight { get; set; }
        public double Length { get; set; }
        public double Wide { get; set; }
        public double Weight { get; set; }


        public override string ToString()
        {
                return base.ToString() + $", Motoroplysninger: {MotorDescription}, Brandstotf: {Fuel}";
        }


    }
}
