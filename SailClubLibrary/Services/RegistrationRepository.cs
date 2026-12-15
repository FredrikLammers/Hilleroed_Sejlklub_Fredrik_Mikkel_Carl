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
        private List<IRegistration> _registrations;

        public RegistrationRepository()  
        {
            //_registrations = MockData.RegistrationData;
            _registrations = new List<IRegistration>();
        }

        public int Count { get { return _registrations.Count; } }

        public void AddRegistration(IRegistration registration)
        {
            
            _registrations.Add(registration);
            
        }

        public IRegistration GetRegistrationByMember(string mobile)
        {
            foreach(IRegistration r in _registrations)
            {
                if(r.Member.Mobile == mobile)
                {
                    return r;
                }
            }
            return null;
        }

        public void RemoveRegistration(IMember member)
        {
            IRegistration? removing = GetRegistrationByMember(member);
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
