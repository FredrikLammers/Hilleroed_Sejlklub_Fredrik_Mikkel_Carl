using SailClubLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Interfaces
{
    public interface IBooking
    {

        #region Properties
        DateTime StartDato { get; set; }
        DateTime EndDato { get; set; }
        bool OutAtSailing { get; set; }
        string Destination { get; set; }
        Member Member { get; set; }
        Boat Boat { get; set; }
        int No { get; set; }
        #endregion

        #region Mothod
        string ToString();
        #endregion

    }
}