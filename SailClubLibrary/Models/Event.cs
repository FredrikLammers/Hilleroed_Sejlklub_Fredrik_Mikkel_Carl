using SailClubLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SailClubLibrary.Models
{
    public class Event : IEvent
    {
        private int _maxDeltager;

        public Event(string date, int maxDeltager, string beskrivelse)
        {
            Date = date;
            MaxDeltager = maxDeltager;
            Beskrivelse = beskrivelse;
        }

        public string Date { get; set; }
        public int MaxDeltager
        { 
            get { return _maxDeltager; }
            set { _maxDeltager = value; }
        }

        public string Beskrivelse { get; set; } 
       
        public override string ToString()
        {
            return $"Dato: {Date}, deltagerne {MaxDeltager}, Beskrivele {Beskrivelse} ";
        }
    }
}
