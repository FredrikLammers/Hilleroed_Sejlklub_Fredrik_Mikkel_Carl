using SailClubLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Interfaces
{
    public interface IBookingRepository
    {
        #region Properties
        int Count { get; set; }
        #endregion

        #region Method
        List<IBooking> GetAll();
        void AddBooking(IBooking booking);
        Booking? GetBookingByNo(int no);
        void DeleteBooking(int no);
        void UpdateBooking(int bookingNo, Booking updateBooking);
        void PrintAllBooking();
        List<IBooking> FindAllBooking();

        List<IBooking> GetBookingListByDate(DateTime date);
        #endregion
    }
}