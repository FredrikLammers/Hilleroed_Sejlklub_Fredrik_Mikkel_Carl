using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Interfaces
{
    public interface IBooking
    {
        string StartDato { get; set; }
        string SlutDato { get; set; }
        bool UdeAtSejle { get; set; }

        string ToString();
    }
}