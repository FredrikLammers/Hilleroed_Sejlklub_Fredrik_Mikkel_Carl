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
        private static Dictionary<string, IBoat> _boatData =
            new Directory<string, IBoat>()
        {
            {"121212", new Boat("hyyge båd","1123222",1990,150,40,50,"nagasagi") }

        };

       public static Dictionary<string, IBoat> BoatData
       {
            get { return _boatData; }
       }


 
    }

}
