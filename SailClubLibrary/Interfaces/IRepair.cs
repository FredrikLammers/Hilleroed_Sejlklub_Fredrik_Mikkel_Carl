using SailClubLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Interfaces
{
    public interface IRepair
    {
        
        #region Properties
        double Price { get; set; }
        string Description { get; set; }
        bool Fixed { get; set; }
        Boat Boat { get; set; }
        int No { get; set; }
        DateTime Date { get; }
        #endregion

        #region Method
        string ToString();
        #endregion

    }
}
