using SailClubLibrary.Models;
using SailClubLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Data
{
    public class MockData
    {
        #region Instance fields
        private static List<IBoat> _boatData =
            new List<IBoat>()
        {
            {new Boat("hyyge båd","1123222",1990,150,40,50,12,"Motor er fin","I haven",BoatType.MOTORBÅD) }

        };

        public static List<IBoat> BoatData
        {
             get { return _boatData; }
        }


 
    }

}
    #endregion