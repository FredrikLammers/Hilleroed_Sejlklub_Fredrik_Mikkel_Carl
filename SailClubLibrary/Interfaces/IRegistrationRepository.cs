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
        List<Registration> GetAll();
        Registration GetRegistrationByNumber(int number);
        void RemoveRegistration(int number);
        void PrintAll();
    }
}
