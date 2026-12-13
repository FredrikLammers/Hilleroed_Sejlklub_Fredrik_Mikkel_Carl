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
        private static Dictionary<string, IEvent> _eventData = new Dictionary<string, IEvent>()
        {
            {"20/5/2022", new Event("20/5/2022",10,"Pouls føselsdag") },
            {"12/1/2012", new Event("12/1/2012",11,"Halloween fest") },
            {"17/1/2017", new Event("17/1/2017",67,"diddy fest") },
        };
        //private static List<Registration> _registrationData =
        //    new List<Registration>()
        //    {
        //        {new Registration(new Event("20/3/2024", 20, "Mikkels fødselsdag"), new Member("kiki", "123456", "vej 1", 2001, MemberRole.Member), "god fødselsdag") },
        //        {new Registration(new Event("21/2/2025", 30, "Mikkels fest"), new Member("sisi", "123444", "vej 2", 2000, MemberRole.Member), "god fest") }

        //    };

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
        
        public static Dictionary<string ,IEvent> EventData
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