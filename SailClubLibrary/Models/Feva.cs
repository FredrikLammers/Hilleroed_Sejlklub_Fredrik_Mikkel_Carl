using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Models
{
    public class Feva : Boat
    {
        public Feva(string name, string model, int buildYear, double hight, double length, double wide, double weight, string status,BoatType boatType) : base(name, model, buildYear, hight, length, wide, weight, status, boatType)
        {

        }

        public override string ToString()
        {
            return base.ToString();
        }



    }
}
