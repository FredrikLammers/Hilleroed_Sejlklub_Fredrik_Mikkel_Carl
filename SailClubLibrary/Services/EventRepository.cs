using SailClubLibrary.Interfaces;
using SailClubLibrary.Models;

namespace SailClubLibrary.Services
{
    public class EventRepository : IEventRepository
    {
        private Dictionary<string, IEvent> _events;

        public EventRepository()
        {
           // _dettegende =
        }

        public int Count { get; set; }

        public void AddEvent(IEvent events)
        {
            if(GetEventByDato(events.Date) == null)
            {
                _events.Add(events.Date, events);
            }
        }

        public List<IEvent> GetAll()
        {
            List<IEvent> get_List = new List<IEvent>();
            //foreach (IEvent x in _event.Values)
            //{
            //    get_List.Add(x);
            //}
            return _events.Values.ToList();
        }

        public IEvent GetEventByDato(string dato)
        {
            return _events.GetValueOrDefault(dato);
            //{
            //    return _event[dato];
            //}
            //return null;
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