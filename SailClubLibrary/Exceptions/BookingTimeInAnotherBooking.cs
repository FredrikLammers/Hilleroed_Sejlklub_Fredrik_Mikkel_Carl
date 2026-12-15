using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Exceptions
{
    public sealed class BookingTimeInAnotherBooking : Exception
    {

        public BookingTimeInAnotherBooking(string massage): base(massage)
        {
            
        }




    }
}
