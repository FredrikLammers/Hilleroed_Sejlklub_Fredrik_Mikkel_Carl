using SailClubLibrary.Interfaces;
using SailClubLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Services
{
    public class BookingRepository : IBookingRepository
    {
        private List< IBooking> _bookings;

        public int Count { get { return _bookings.Count; } set; }


        public void Addbooking(IBooking booking)
        {    
            _bookings.Add(booking);   
        }

        public List<IBooking> GetAll()
        {
            return _bookings;
        }

        public void PrintAllBooking()
        {
            foreach (IBooking bk in _bookings)
            {
                Console.WriteLine(bk.ToString());
            }
        }
    }
}
