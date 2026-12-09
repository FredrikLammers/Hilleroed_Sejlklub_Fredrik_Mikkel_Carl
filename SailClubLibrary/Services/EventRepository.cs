using SailClubLibrary.Interfaces;
using SailClubLibrary.Models;

namespace SailClubLibrary.Services
{
    public class EventRepository : IEventRepository
    {
        private Dictionary<string, IEvent> _event;

        public EventRepository()
        {
           // _dettegende =
        }

        public int Count { get; set; }

        public void AddEvent(IEvent events)
        {
            if(GetEventByDato(events.Date) == null)
            {
                _event.Add(events.Date, events);
            }
        }

        public List<IEvent> GetAll()
        {
            List<IEvent> get_List = new List<IEvent>();
            //foreach (IEvent x in _event.Values)
            //{
            //    get_List.Add(x);
            //}
            return _event.Values.ToList();
        }

        public IEvent GetEventByDato(string dato)
        {
            return _event.GetValueOrDefault(dato);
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
            foreach(IEvent c in _event.Values)
            {
                retrunlist.Add(c);
            }
            return retrunlist;
        }

        public void PrintAllEvnt()
        {
            foreach (Event x in _event.Values)
            {
                Console.WriteLine($"{x.ToString()}");
            }
        }

        public void ReMoveEveent(string Dato)
        {
           if (_event.ContainsKey(Dato))
           {
                _event.Remove(Dato);
           }
        }

        public List<IEvent> DeltagerTilEvent(string Deltager)
        {
            throw new NotImplementedException();
        }
    }
}