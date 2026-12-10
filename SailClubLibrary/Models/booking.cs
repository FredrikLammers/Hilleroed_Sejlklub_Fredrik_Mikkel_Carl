using SailClubLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Models
{
    public class booking
    {


        public booking(string startdato,string slutdato, bool udeatsejle)
        {
            startdato = StartDato;
            slutdato = SluttDato;
            udeatsejle = UdeAtSejle;
        }

        public string StartDato { get; set; }
        public string SlutDato { get; set; }
        public bool UdeAtSejle { get; set; }
        public string Destination { get; set; }
        public Member Member { get; set; }
        public Boat Boat { get; set; }


        public override string ToString()
        {
            return $"StartDato {StartDato}, SlutDato {SluttDato}, UdeAtSejle {UdeAtSejle}";
        }
    }
}
