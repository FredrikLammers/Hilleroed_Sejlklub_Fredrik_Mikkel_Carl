using SailClubLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Interfaces
{
    public interface IMember
    {
        #region Properties
        string Name { get; set; }
        string Mobile { get; set; }
        string Adress { get; set; }
        int BirthYear { get; set; }
        #endregion
        MemberRole RoleType { get; set; }
        #region Methods
        string ToString();
        #endregion
    }
}
