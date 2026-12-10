using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Models
{
    public class SailBoat : Boat
    {

        #region Instant Feild
        private int _sailNo;
        #endregion

        #region Constructor
        public SailBoat(string name, string model, int buildYear, double hight, double length, double wide, double weight, string status, BoatType boatType, int sailnNo) : base(name, model, buildYear, hight, length, wide, weight, status,boatType)
        {
            SailNo = sailnNo;
            
        }
        #endregion

        #region Properties
        public int SailNo 
        {
            get { return _sailNo; } 
            set {_sailNo = value; }
        }
        #endregion

        #region Method
        public override string ToString()
        {
            return base.ToString() + $", Sejlnummer: {SailNo}";
        }
        #endregion

    }
}
