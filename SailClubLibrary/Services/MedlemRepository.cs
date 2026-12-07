using SailClubLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Services
{
    public class MedlemRepository : IMedlemRepository
    {
        private Dictionary<string, IMedlem> _medlemmer;
        public int Count { get; set; }

        public MedlemRepository()
        {

        }

        public void AddMedlem(IMedlem medlem)
        {
            if(GetMedlemByMobile(medlem.Mobile) == null)
            {
                _medlemmer.Add(medlem.Mobile, medlem);
            }
        }

        public IMedlem GetMedlemByMobile(string mobile)
        {
            if(_medlemmer.ContainsKey(mobile))
            {
                return _medlemmer[mobile];
            }
            return null;
        }

        public void RemoveMedlem(string mobile)
        {
            if(_medlemmer.ContainsKey(mobile))
            {
                _medlemmer.Remove(mobile);
            }
        }

        public void PrintAllMedlemmer()
        {
            foreach(IMedlem m in _medlemmer.Values)
            {
                Console.WriteLine($"Name: {m.Name} Mobile: {m.Mobile} Adress: {m.Adress} BirthYear: {m.BirthYear}.");
                Console.WriteLine();
            }
        }
    }
}
