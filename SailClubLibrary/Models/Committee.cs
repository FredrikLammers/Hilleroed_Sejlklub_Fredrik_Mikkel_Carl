using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Models
{
    public class Committee : Member
    {
        public bool IsCommittee { get; set; }
        public CommitteeRole RoleType { get; set; }
        public Committee(string name, string mobile, string adress, int birthYear, bool isCommittee, CommitteeRole roleType):base(name, mobile, adress, birthYear)
        {
            IsCommittee = isCommittee;
            RoleType = roleType;
        }

        public override string ToString()
        {
            return base.ToString() + $" - bestyrelse med Rollen: {RoleType},";
        }
    }
}
