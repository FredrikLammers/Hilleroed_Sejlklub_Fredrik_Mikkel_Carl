using SailClubLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Interfaces
{
    public interface IRegistrationRepository
    {
        int Count { get; }

        void AddRegistration(IRegistration registration);
        IRegistration GetRegistrationByMember(string mobile);
        void RemoveRegistration(string mobile);
        bool GetRegistrationExists(IEvent events, IMember member);
        void PrintAll();
    }
}
