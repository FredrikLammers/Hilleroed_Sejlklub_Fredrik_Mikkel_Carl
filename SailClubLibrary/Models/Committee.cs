using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Models
{
    public class Committee : Member
    {
        public bool IsCommittee { get; set; }
        public Committee(string name, string mobile, string adress, int birthYear, bool isCommittee):base(name, mobile, adress, birthYear)
        {
            IsCommittee = isCommittee;
        }

        public override string ToString()
        {
            return base.ToString() + " Committee member.";
        }
    }
}
