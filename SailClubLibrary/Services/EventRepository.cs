using SailClubLibrary.Interfaces;
using SailClubLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Services
{
    public class EventRepository : IEvenetRepository
    {
        private Dictionary<string, IEvent> _event;

        public EventRepository()
        {
           // _dettegende =
        }

        public int Count { get; set; }

        public void AddEvent(IEvent events)
        {
            if(GetEventByDato(events.Dato) == null)
            {
                _event.Add(events.Dato, events);
            }
        }

        public List<IEvent> GetAll()
        {
            List<IEvent> get_List = new List<IEvent>();
            foreach (IEvent x in _event.Values)
            {
                get_List.Add(x);
            }
            return get_List;
        }

        public IEvent GetEventByDato(string dato)
        {
            if (_event.ContainsKey(dato))
            {
                return _event[dato];
            }
            return
        }


        public List<IEvent> DeltagerTilEvent()
        {
            throw new NotImplementedException();
        }

        public List<IEvent> FindAllEvents()
        {
            List<IEvent> retrunlist = new List<IEvent>();
            foreach(IEvent c in _event.Values)
            {
                if (c.e == true)
                {
                    retrunlist.Add(c);
                }
            }
            return retrunlist;
        }

        public void PrintAllEvnt()
        {
            foreach (Event x in _event.Values)
            {
                Console.WriteLine($"{x.Dettagende}, {x.Beskrivelse}, {x.Dato}");
            }
        }

        public void ReMoveEveent(string Dato)
        {
           if (_event.ContainsKey(Dato))
           {
                _event.Remove(Dato);
           }
        }

        
    }
}

