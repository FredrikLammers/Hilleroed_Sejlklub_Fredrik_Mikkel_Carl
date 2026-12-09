using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Models
{
    public class Booking
    {


        public Booking(string startdato,string slutdato, bool udeatsejle)
        {
            StartDato = startdato;
            SluttDato = slutdato; 
            udeatsejle = UdeAtSejle;
        }

        public string StartDato { get; set; }
        public string SluttDato { get; set; }
        public bool UdeAtSejle { get; set; }

        public override string ToString()
        {
            return $"StartDato {StartDato}, SlutDato {SluttDato}, UdeAtSejle {UdeAtSejle}";
        }
    }
}
