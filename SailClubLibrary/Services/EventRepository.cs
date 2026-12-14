using SailClubLibrary.Data;
using SailClubLibrary.Interfaces;
using SailClubLibrary.Models;

namespace SailClubLibrary.Services
{
    public class EventRepository : IEventRepository
    {
        private Dictionary<string, IEvent> _events;

        public EventRepository()
        {
            _events = MockData.EventData;
        }

        public int Count { get { return _events.Count; } }


        public void AddEvent(IEvent events)
        {
            if(GetEventByDate(events.Date) == null)
            {
                _events.Add(events.Date, events);
            }
        }

        public List<IEvent> GetAll()
        {
            List<IEvent> get_List = new List<IEvent>();

            return get_List;
        }

        public IEvent GetEventByDate(string date)
        {
            if(_events.ContainsKey(date))
            {
                return _events[date];
            }
            return null;
        }

        public List<IEvent> AntalDeltagereTilEvent()
        {
            throw new NotImplementedException();
        }

        public List<IEvent> FindAllEvents()
        {
            List<IEvent> retrunlist = new List<IEvent>();
            foreach(IEvent c in _events.Values)
            {
                retrunlist.Add(c);
            }
            return retrunlist;
        }

        public void PrintAllEvent()
        {
            foreach (IEvent x in _events.Values)
            {
                Console.WriteLine($"{x.ToString()}");
                Console.WriteLine();
            }
        }

        public void RemoveEvent(string Dato)
        {
           if (_events.ContainsKey(Dato))
           {
                _events.Remove(Dato);
           }
        }

    }
}