using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Models
{
    public class Medlem
    {
        public Medlem(string name, string tlf, string adress, int birthYear)
        {
            Name = name;
            Tlf = tlf;
            Adress = adress;
            BirthYear = birthYear;
        }

        public string Name { get; set; }
        public string Tlf { get; set; }
        public string Adress { get; set; }
        public int BirthYear { get; set; }

        public override string ToString()
        {
            return $"Name: {Name} Tlf: {Tlf} Adress: {Adress} BirthYear: {BirthYear}";
        }
    }
}
