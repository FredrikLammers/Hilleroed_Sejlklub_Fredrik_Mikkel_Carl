using SailClubLibrary.Interfaces;

namespace SailClubLibrary.Models
{
    public class Event : IEvent
    {
        //List<Registration> _registarionpatisions;

        private int _maxParticipants;
        private int _number;
        private static int _counter;

        public Event(string date, int maxParticipants, string description)
        {
            Date = date;
            MaxParticipants = maxParticipants;
            Description = description;
            Number = ++_counter;
        }

        public string Date { get; set; }
        public int MaxParticipants
        { 
            get { return _maxParticipants; }
            set { _maxParticipants = value; }
        }
        public int Number
        {
            get { return _number; }
            set { _number = value; }
        }

        public string Description { get; set; } 
       
        public override string ToString()
        {
            return $"Dato: {Date}, maks antal deltagerer {MaxParticipants}, Beskrivele {Description}, event nr. {Number} ";
        }
    }
}