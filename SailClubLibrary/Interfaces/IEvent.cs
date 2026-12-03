using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Interfaces
{
    public interface IEvent
    {
        string Dato { get; set; }
        int Dettagende { get; set; }
        string Beskrivelse { get; set; }

        string ToString();



    }
}
