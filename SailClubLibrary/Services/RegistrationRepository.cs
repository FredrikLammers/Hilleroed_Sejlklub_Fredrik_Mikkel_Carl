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
            MockData.EventData.ToString();
        }

        public int Count { get { return _registrations.Count; } }

        public void AddRegistration(Registration registration)
        {
            if(GetRegistrationByNumber(registration.Nr) == null)
            {
                _registrations.Add(registration);
            }
        }

        public List<Registration> GetAll()
        {
           // List<Registration> regList = new List<Registration>();

            List<Registration> regList = new List<Registration>();

            return _registrations;
           
        }

        public Registration GetRegistrationByNumber(int number)
        {
            foreach(Registration r in _registrations)
            {
                if(r.Nr == number)
                {
                    return r;
                }
            }
            return null;
        }

        public void RemoveRegistration(int number)
        {
            foreach(Registration r in _registrations)
            {
                if(GetRegistrationByNumber(r.Nr) != null)
                {
                    _registrations.Remove(r);
                }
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
