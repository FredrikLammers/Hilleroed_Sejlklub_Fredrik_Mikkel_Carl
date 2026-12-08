using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Interfaces
{
    public interface IEventRepository
    {
        int Count { get;  }
        List<IEvent> GetAll();
        void AddEvent(IEvent events);
        IEvent GetEventByDato(string dato);
        void ReMoveEveent(string Dato);
        void PrintAllEvnt();
        List<IEvent> FindAllEvents();
        public List<IEvent> DeltagerTilEvent(string Deltager);

    }
}
