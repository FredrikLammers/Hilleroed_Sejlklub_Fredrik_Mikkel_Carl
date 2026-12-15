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
        IRegistration GetRegistrationByMember(IMember member);
        void RemoveRegistration(IMember member);
        void PrintAll();
    }
}
