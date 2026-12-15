using SailClubLibrary.Data;
using SailClubLibrary.Interfaces;
using SailClubLibrary.Models;

namespace SailClubLibrary.Services
{
    public class EventRepository : IEventRepository
    {
        private List<IEvent> _events;

        public EventRepository()
        {
            _events = MockData.EventData;
        }

        public int Count { get { return _events.Count; } }


        public void AddEvent(IEvent events)
        {
            if(GetEventByDate(events.Date) == null)
            {
                _events.Add(events);
            }
        }

        public List<IEvent> GetAll()
        {
            List<IEvent> get_List = new List<IEvent>();

            return get_List;
        }
         
        public List<IEvent> GetEventByDate(string date)
        {
            List<IEvent> geteventsbydate = new List<IEvent>();
            
            foreach(IEvent Gd in _events)
            {
                if(Gd.Date == date)
                {
                    geteventsbydate.Add(Gd);
                }
            }
            return geteventsbydate;
        }
        
        //ikke sikker på at den virker. 
        public int AntalDeltagereTilEvent(int number)
        {
            int AntalTilevent = 0;
            foreach(Event evt in _events)
            {
                if(evt.Number == number)
                {
                    AntalTilevent = AntalTilevent+1;
                }
            }
            return AntalTilevent;
        }

        public IEvent FindEvent(int number)
        {
            foreach (IEvent FE in _events)
            {
                if (FE.Number == number)
                    return FE;
            }
            return null;
        }

        public List<IEvent> FindAllEvents()
        {
            List<IEvent> retrunlist = new List<IEvent>();
            
            foreach(IEvent c in _events)
            {
                retrunlist.Add(c);
            }
            return retrunlist;
        }

        public void PrintAllEvent()
        {
            foreach (IEvent x in _events)
            {
                Console.WriteLine($"{x.ToString()}");
                Console.WriteLine();
            }
        }

        //skal lige tjekkes.
        public IEvent GetEventbynumber(int number)
        {
            foreach (IEvent e in _events)
            {
                if(e.Number == number)
                {
                    return e;
                }
            }

            return null;
        }

        public void RemoveEvent(int number)
        {
            IEvent? deleteEvent = GetEventbynumber(number);
             
            if(deleteEvent  != null)
            {
                _events.Remove(deleteEvent);
            }
        }
    }
}