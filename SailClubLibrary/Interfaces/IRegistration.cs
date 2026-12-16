using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Interfaces
{
    public interface IRegistration
    {
        IMember Member { get; set; }
        int Nr { get; set; }
        string Comment { get; set; }
        IEvent Event { get; set; }
        string ToString();
    }
}
