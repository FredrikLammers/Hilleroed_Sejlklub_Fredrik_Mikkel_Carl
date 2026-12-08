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
                {"200000", new Committee("mikmik", "200000", "Brandsbjergvej 68", 2004, true, CommitteeRole.Formand) }
            };
        private static List<IBoat> _boatData =
            new List<IBoat>()
            {
            {new Boat("hygge båd","1123222",1990,150,40,50,12,"Motor er fin","I haven",BoatType.MOTORBÅD) },
            {new Boat("Titanic","Model 1",1995,180,400,500,120,"5 Motor","I havet",BoatType.MOTORBÅD)  }
            };

       


        #endregion

        public static List<IBoat> BoatData
       {
            get { return _boatData; }
       }

        public static Dictionary<string,IMember> MemberData
        {
            get { return _memberData; }
        }
        


 
    }

}
    