using SailClubLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Interfaces
{
    public interface IRegistrationRepository
    {
        int Count { get; }

        void AddRegistration(Registration registration);
        Registration GetRegistrationByMember(IMember member);
        void RemoveRegistration(IMember member);
        void PrintAll();
    }
}
