using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Models
{
    public class SailBoat : Boat
    {

        private int _sailNo;
        private static int _counter = 0;


        public SailBoat(string name, string model, int buildYear, double hight, double length, double wide, double weight, string status, BoatType boatType, int sailnNo) : base(name, model, buildYear, hight, length, wide, weight, status,boatType)
        {
            SailNo = ++_counter;
            
        }

        public int SailNo 
        {
            get { return _sailNo; } 
            set {_sailNo = value; }
        }
        


        public override string ToString()
        {
            return base.ToString() + $", Sejlnummer: {SailNo}";
        }


    }
}
