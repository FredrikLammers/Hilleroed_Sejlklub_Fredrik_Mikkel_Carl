using SailClubLibrary.Models;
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
        List <IEvent> GetEventByDate(string dato);
        void PrintAllEvent();
        IEvent FindEvent(int number);
        IEvent GetEventbynumber(int number);
        void RemoveEvent(int number);
        List<IEvent> FindAllEvents();
    }
}