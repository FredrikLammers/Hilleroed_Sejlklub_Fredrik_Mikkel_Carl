using SailClubLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Models
{
    public class Tilmelding
    {
        public IMember Member { get; set; }
        public IEvent Event { get; set; }
        public int Nr { get; set; }
        private static int Counter = 0;
        public Tilmelding(IEvent theEvent, IMember member)
        {
            Nr = ++Counter;
            Member = member;
            Event = theEvent;
        }

        public override string ToString()
        {
            return $" {Member.Name} er den {Nr}. der har tilmeldt sig til eventet på {Event.Date}. ";
        }

    }
}
