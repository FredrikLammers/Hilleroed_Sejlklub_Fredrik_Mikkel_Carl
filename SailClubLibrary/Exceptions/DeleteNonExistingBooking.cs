using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Exceptions
{
    public sealed class DeleteNonExistingBooking : Exception
    {

        public DeleteNonExistingBooking(string message):base(message)
        {
            
        }
        


    }
}
