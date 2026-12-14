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
        private Dictionary<int, IBooking> _booking;
        #endregion

        #region Constructor
        public BookingRepository()
        {
            _booking = new Dictionary<int, IBooking>(); 
        }
        #endregion

        #region Properties
        public int Count { get; set; }
        #endregion

        #region Method
        public void Addbooking(IBooking booking)
        {
            
            if (GetBookingByNo(booking.No) == null)
            {
                _booking.Add(booking.No,booking);
                booking.Boat.Status = "Booked ";
                booking.OutAtSailing = true;
            }


        }

        public List<IBooking> FindAllBooking()
        {
            List<IBooking> bookedBookings = new List<IBooking>();
            foreach (IBooking b in _booking.Values)
            {
                if (b.OutAtSailing == true)
                {
                    bookedBookings.Add(b);
                }
            }

            return bookedBookings;
        }

        public List<IBooking> GetAll()
        {
            List<IBooking> getList = new List<IBooking>();
            foreach (IBooking b in _booking.Values)
            {
                getList.Add(b);
            }
            return getList;
        }

        public void PrintAllBooking()
        {
            foreach(IBooking b in _booking.Values)
            {
                Console.WriteLine($"{b.No} * {b.Boat.No} - {b.Boat.Model} : {b.Member.Name} - {b.Member.Mobile}");
                Console.WriteLine();
            }

        }

        public Booking? GetBookingByNo(int no)
        {
            foreach (Booking b in _booking.Values)
            {
                if (b.No == no)
                {
                    return b;
                }
            }
            return null;
        }

        public void DeleteBooking(int no)
        {
            if (_booking.ContainsKey(no) != null)
            {
                _booking.Remove(no);
            }
        }

        public void UpdateBooking(int bookingNo, Booking updateBooking)
        {
            for (int i = 0; i < _booking.Count; i++)
            {
                if (_booking[i].No == bookingNo)
                {
                    _booking[i].Boat = updateBooking.Boat;
                    _booking[i].Member = updateBooking.Member;
                }
            }
        }
        #endregion

    }
}
