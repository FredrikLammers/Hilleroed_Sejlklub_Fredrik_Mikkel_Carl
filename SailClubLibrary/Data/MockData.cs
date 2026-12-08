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
        private static Dictionary<string, IMember> _memberData =
            new Dictionary<string, IMember>()
            {
                {"204578", new Member("Riki", "204578", "kistevej 68", 2004) },
                {"200000", new Committee("mikmik", "200000", "Brandsbjergvej 68", 2004, true) }
            };
        private static List<IBoat> _boatData =
            new List<IBoat>()
            {
            {new LaserJolle("hygge båd","1123222",1990,150,40,50,12,"I haven",BoatType.LASERJOLLE) },
            {new MotorBoat("Titanic","Model 1",1995,180,400,500,120,"I havet",BoatType.MOTORBÅDE,"5 Motor","Benzin")  }
            };




        #endregion

        #region Properties
        public static List<IBoat> BoatData
       {
            get { return _boatData; }
       }

        public static Dictionary<string,IMember> MemberData
        {
            get { return _memberData; }
        }



        #endregion
    }

}
    