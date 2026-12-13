using SailClubLibrary.Data;
using SailClubLibrary.Interfaces;
using SailClubLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Services
{
    public class RegistrationRepository : IRegistrationRepository
    {
        private List<Registration> _registrations;

        public RegistrationRepository()  
        {
            //_registrations = MockData.RegistrationData;
            _registrations = new List<Registration>();
        }

        public int Count { get { return _registrations.Count; } }

        public void AddRegistration(Registration registration)
        {
            if(GetRegistrationByMember(registration.Member) == null)
            {
                _registrations.Add(registration);
            }
        }

        public Registration GetRegistrationByMember(IMember member)
        {
            foreach(Registration r in _registrations)
            {
                if(r.Member == member)
                {
                    return r;
                }
            }
            return null;
        }

        public void RemoveRegistration(IMember member)
        {
            Registration? removing = GetRegistrationByMember(member);
            if (removing != null)
            {
                _registrations.Remove(removing);
            }
        }

        public void PrintAll()
        {
            foreach(Registration r in _registrations)
            {
                Console.WriteLine(r.ToString());
            }
        }
    }
}
