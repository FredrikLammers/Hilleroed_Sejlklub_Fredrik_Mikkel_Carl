using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Interfaces
{
    public interface IEvenetRepository
    {
        int Count { get;  }
        List<IEvent> GetAll();
        void AddEvent(IEvent events);
        IEvent GetEcentByDato(string dato);
        void ReMoveEveent(string Dato);
        void PrintAllEvnt();
        List<IEvent> FindAllEvents();
        public List<IEvent> DeltagerTilEvent();

    }
}
