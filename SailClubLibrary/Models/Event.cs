using SailClubLibrary.Interfaces;

namespace SailClubLibrary.Models
{
    public class Event : IEvent
    {
        private int _maxDeltager;
        private int _number;
        private static int _counter;

        public Event(string date, int maxDeltager, string description)
        {
            Date = date;
            MaxDeltager = maxDeltager;
            Description = description;
            _number = ++_counter;
        }

        public string Date { get; set; }
        public int MaxDeltager
        { 
            get { return _maxDeltager; }
            set { _maxDeltager = value; }
        }
        public int Number
        {
            get { return _number; }
        }

        public string Description { get; set; } 
       
        public override string ToString()
        {
            return $"Dato: {Date}, deltagerne {MaxDeltager}, Beskrivele {Description}, {Number} ";
        }
    }
}