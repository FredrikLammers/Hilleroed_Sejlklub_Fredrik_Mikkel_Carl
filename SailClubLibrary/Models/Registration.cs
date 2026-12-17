using SailClubLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Models
{
    public class Registration : IRegistration
    {
        public IMember Member { get; set; }
        public IEvent Event { get; set; }
        public int Nr { get; set; }
        public string Comment { get; set; }
        private static int _counter = 0;
        public Registration(IEvent theEvent, IMember member, string comment)
        {
            Nr = ++_counter;
            Member = member;
            Event = theEvent;
            Comment = comment;
            
        }


        public override string ToString()
        {
            return $"den {Nr}. {Member.Name} har tilmeldt sig til event nr. {Event.Number} (Kommentar '{Comment}') ";
        }

    }
}
