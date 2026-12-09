using SailClubLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SailClubLibrary.Models
{
    public class Event : IEvent
    {
        private int _deltager;

        public Event(string date, int deltager, string beskrivelse)
        {
            date = Date ;
            deltager = Deltager;
            beskrivelse = Beskrivelse;
        }

        public string Date { get; set; }
        public int Deltager
        { 
            get { return _deltager; }
            set { _deltager = value; }
        }

        public string Beskrivelse { get; set; } 
       
        public override string ToString()
        {
            return $"Dato: {Date}, deltagerne {Deltager}, Beskrivele {Beskrivelse} ";
        }
    }
}
