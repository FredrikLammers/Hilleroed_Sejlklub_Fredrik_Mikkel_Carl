using SailClubLibrary.Interfaces;
using SailClubLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Services
{
    public class BookingRepository : IBookingRepository
    {
        #region Instant Field
        private Dictionary<int, Booking> _booking;
        #endregion

        #region Constructor
        public BookingRepository()
        {
            _booking = new Dictionary<int, Booking>();
        }
        #endregion

        #region Properties
        public int Count { get; set; }
        #endregion

        #region Method
        public void Addbooking(Booking booking)
        {
            if (GetBookingByNo(booking.No) == null)
            {
                _booking.Add(booking.No, booking);
            }
        }
        
        public List<IBooking> FindAllBookedBookings()
        {
            List<IBooking> bookedBooking = new List<IBooking>();
            foreach (IBooking b in _booking.Values)
            {
                if (b.Boat.Status == "Booked")
                {
                    bookedBooking.Add(b);
                }
            }
            return bookedBooking;
        }

        public List<IBooking> GetAll()
        {
            List<IBooking> get_List = new List<IBooking>();
            foreach (IBooking b in _booking.Values)
            {
                get_List.Add(b);
            }
            return get_List;
        }

        public void PrintAllBooking()
        {
            List<IBooking> list = GetAll();
            foreach (IBooking b in _booking.Values)
            {
                Console.WriteLine($"{b.No} * {b.Member.Name} - {b.Member.Mobile} | {b.Boat.Name} - {b.Boat.Status} - {b.Boat.Destination} |");
                Console.WriteLine();
            }
        }
        public Booking? GetBookingByNo(int bookingNo)
        {
            if (_booking.ContainsKey(bookingNo))
            {
                return _booking[bookingNo];
            }
            return null;
        }

        #endregion
    }
}
