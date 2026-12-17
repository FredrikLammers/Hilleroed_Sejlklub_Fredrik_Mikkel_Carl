using SailClubLibrary.Interfaces;
using SailClubLibrary.Models;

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
            if(GetRegistrationByMember(registration.Member.Mobile) == null)
            {
                _registrations.Add(registration);
            }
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

        public void RemoveRegistration(string mobile)
        {
            IRegistration? removing = GetRegistrationByMember(mobile);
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

        public int AntalDeltagereTilEvent(int number)
        {
            int AntalTilevent = 0;
            foreach (Registration evt in _registrations)
            {
                if (evt.Nr == number)
                {
                    AntalTilevent = AntalTilevent + 1;
                }
            }
            return AntalTilevent;
        }

    }
}
