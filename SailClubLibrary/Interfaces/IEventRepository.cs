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
        void RemoveEvent(string Dato);
        void PrintAllEvent();
        List<IEvent> FindAllEvents();
    }
}
