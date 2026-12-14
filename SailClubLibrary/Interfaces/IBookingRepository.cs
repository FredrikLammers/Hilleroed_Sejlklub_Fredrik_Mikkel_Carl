using SailClubLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Interfaces
{
    public interface IBookingRepository
    {
        int Count { get; set; }
        List<IBooking> GetAll();
        void Addbooking(Booking booking);
        
        void PrintAllBooking();
        List<IBooking> FindAllBookedBookings();

        Booking? GetBookingByNo(int bookingNo);
    }
}
