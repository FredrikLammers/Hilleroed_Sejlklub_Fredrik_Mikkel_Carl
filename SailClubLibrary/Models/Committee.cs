using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Models
{
    public class Committee : Member
    {
        #region Properties
        public bool IsCommittee { get; set; }
        #endregion

        #region Construktor
        public Committee(string name, string mobile, string adress, int birthYear, bool isCommittee, MemberRole roleType):base(name, mobile, adress, birthYear, roleType)
        {
            IsCommittee = isCommittee;
        }
        #endregion

        #region Methods
        public override string ToString()
        {
            return base.ToString();
        }
        #endregion
    }
}
