using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Models
{
    public class Committee : Member
    {
        public bool IsCommittee { get; set; }
        public MemberRole RoleType { get; set; }
        public Committee(string name, string mobile, string adress, int birthYear, bool isCommittee, MemberRole roleType):base(name, mobile, adress, birthYear, roleType)
        {
            IsCommittee = isCommittee;
            RoleType = roleType;
        }

        public override string ToString()
        {
            return base.ToString();
        }
    }
}
