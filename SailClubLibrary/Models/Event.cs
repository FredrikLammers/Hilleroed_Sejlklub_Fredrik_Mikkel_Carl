using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Models
{
    public class Event
    {
        private int _dettegende;

        public Event(string dato, int dettagende, string beskrivelse)
        {
            dato = Dato;
            dettagende = Dettagende;
            beskrivelse = Beskrivelse;
        }

        public string Dato { get; set; }
        public int Dettagende
        { 
            get { return _dettegende; }
            set { _dettegende = value; }
        }

        public string Beskrivelse { get; set; }

        public override string ToString()
        {
            return $"Dato: {Dato}, deltagerne {Dettagende}, Beskrivele {Beskrivelse} ";
        }
    }
}
