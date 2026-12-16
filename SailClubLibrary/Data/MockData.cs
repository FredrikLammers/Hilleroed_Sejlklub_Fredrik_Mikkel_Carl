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
                {"204578", new Member("Riki", "204578", "kistevej 68", 2004, MemberRole.Member) },
                {"432122", new Member("Laura", "432122", "klippevej 62", 2008, MemberRole.Member) },
                {"123444", new Member("Kasper", "123444", "kustrupvej 66", 2006, MemberRole.Member) },
                {"200000", new Committee("mikmik", "200000", "Brandsbjergvej 68", 2004, true, MemberRole.Formand) },
                {"304540", new Committee("Torben", "304540", "Skollingevej 12", 1953, true, MemberRole.Næstformand) },
                {"202132", new Committee("Kirsten", "202132", "Dråbevej 78", 1994, true, MemberRole.Sekretær) }
            };
        private static List<IBoat> _boatData =
            new List<IBoat>()
            {
            {new SailBoat("hygge båd","1123222",1990,150,40,50,12,BoatType.LASERJOLLE,510) },
            {new MotorBoat("Titanic","Model 1",1995,180,400,500,120,BoatType.RIB,"5 Motor","Benzin")  }
            };
        private static List<IEvent> _eventData = new List<IEvent>()
        {
            {new Event("20/5/2027",10,"Pouls føselsdag") },
            {new Event("12/1/2027",11,"Halloween fest") },
            {new Event("17/1/2027",67,"sjel fest") },
            {new Event("17/7/2027",55,"grill fest") }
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
        
        public static List<IEvent> EventData
        {
            get { return _eventData; }
        }

        //public static List<Registration> RegistrationData
        //{
        //    get { return _registrationData; }
        //}
        #endregion
    }
}