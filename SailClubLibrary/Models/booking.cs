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
        public string SluttDato { get; set; }
        public bool UdeAtSejle { get; set; }

        public override string ToString()
        {
            return $"StartDato {StartDato}, SlutDato {SluttDato}, UdeAtSejle {UdeAtSejle}";
        }
    }
}
