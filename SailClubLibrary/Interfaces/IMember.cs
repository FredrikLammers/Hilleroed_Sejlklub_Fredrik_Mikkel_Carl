using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Interfaces
{
    public interface IMember
    {
        string Name { get; set; }
        string Mobile { get; set; }
        string Adress { get; set; }
        int BirthYear { get; set; }

        string ToString();
    }
}
