using SailClubLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Services
{
    public class BookingRepository : IBookingRepository
    {
        private Dictionary<string, IBooking> _booking;

        public int Count { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }




        public void Addbooking(IBooking booking)
        {
            throw new NotImplementedException();
        }

        public List<IBooking> FindAllBooking()
        {
            throw new NotImplementedException();
        }

        public List<IBooking> GetAll()
        {
            throw new NotImplementedException();
        }

        public void PrintAllBooking()
        {
            throw new NotImplementedException();
        }
    }
}
