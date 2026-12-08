using SailClubLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SailClubLibrary.Models
{
    public class Event : IEventRepository
    {
        private int _deltager;

        public Event(string date, int deltager, string beskrivelse)
        {
            date = Date ;
            deltager = Deltager;
            beskrivelse = Beskrivelse;
        }

        public string Date { get; set; }
        public int Deltager
        { 
            get { return _deltager; }
            set { _deltager = value; }
        }

        public string Beskrivelse { get; set; }

        public int Count => throw new NotImplementedException();

        public void AddEvent(IEvent events)
        {
            throw new NotImplementedException();
        }

        public List<IEvent> DeltagerTilEvent()
        {
            throw new NotImplementedException();
        }

        public List<IEvent> FindAllEvents()
        {
            throw new NotImplementedException();
        }

        public List<IEvent> GetAll()
        {
            throw new NotImplementedException();
        }

        public IEvent GetEventByDato(string dato)
        {
            throw new NotImplementedException();
        }

        public void PrintAllEvnt()
        {
            throw new NotImplementedException();
        }

        public void ReMoveEveent(string Dato)
        {
            throw new NotImplementedException();
        }

        public override string ToString()
        {
            return $"Dato: {Date}, deltagerne {Deltager}, Beskrivele {Beskrivelse} ";
        }
    }
}
