using SailClubLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Interfaces
{
    public interface IBooking
    {
        DateTime StartDato { get; set; }
        DateTime SlutDato { get; set; }
        bool UdeAtSejle { get; set; }
        string Destination { get; set; }
        Member Member { get; set; }
        Boat Boat { get; set; }
        int bookingNumber { get; set; }

        string ToString();
    }
}