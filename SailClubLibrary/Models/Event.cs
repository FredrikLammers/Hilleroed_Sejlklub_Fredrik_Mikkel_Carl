using SailClubLibrary.Interfaces;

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