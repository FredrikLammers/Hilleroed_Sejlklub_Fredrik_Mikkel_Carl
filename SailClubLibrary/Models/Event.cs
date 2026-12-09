using SailClubLibrary.Interfaces;

namespace SailClubLibrary.Models
{
    public class Event : IEvent
    {
        private int _antaldeltager;

        public Event(string date, int antaldeltager, string beskrivelse)
        {
            date = Date ;
            antaldeltager = Antaldeltager;
            beskrivelse = Beskrivelse;
        }

        public string Date { get; set; }
        public int Antaldeltager
        { 
            get { return _antaldeltager; }
            set { _antaldeltager = value; }
        }

        public string Beskrivelse { get; set; } 
       
        public override string ToString()
        {
            return $"Dato: {Date}, deltagerne {Antaldeltager}, Beskrivele {Beskrivelse} ";
        }
    }
}