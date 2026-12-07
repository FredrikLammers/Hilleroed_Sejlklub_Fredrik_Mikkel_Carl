using SailClubLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Models
{
    public class Medlem : IMedlem
    {

        private int _birthYear;

        public Medlem(string name, string mobile, string adress, int birthYear)
        {
            Name = name;
            Mobile = mobile;
            Adress = adress;
            BirthYear = birthYear;
        }

        public string Name { get; set; }
        public string Mobile { get; set; }
        public string Adress { get; set; }
        public int BirthYear 
        { 
            get { return _birthYear; } 
            set { _birthYear = value; }
        }

        public override string ToString()
        {
            return $"Name: {Name} Tlf: {Mobile} Adress: {Adress} BirthYear: {BirthYear}";
        }
    }
}
