using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Interfaces
{
    public interface IEvent
    {
        string Date { get; set; }
        int MaxDeltager { get; set; }
        string Beskrivelse { get; set; }

        string ToString();

    }
}