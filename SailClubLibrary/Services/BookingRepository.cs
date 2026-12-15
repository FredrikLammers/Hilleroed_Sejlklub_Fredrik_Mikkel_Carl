using SailClubLibrary.Exceptions;
using SailClubLibrary.Interfaces;
using SailClubLibrary.Models;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace SailClubLibrary.Services
{
    public class BookingRepository : IBookingRepository
    {
        
        #region Instant Field
        private List<IBooking> _booking;
        #endregion

        #region Constructor
        public BookingRepository()
        {
            _booking = new List<IBooking>(); 
        }
        #endregion

        #region Properties
        public int Count { get; set; }
        #endregion

        #region Method
        public void AddBooking(IBooking booking)
        {
            GetBookingByNo(booking.Boat.No);
            foreach (IBooking b in _booking)
            {
                if (b.Boat.No == booking.Boat.No && b.Boat.Status == "Booked")
                {
                    throw new BookingTimeInAnotherBooking("Båden er alderade booket");
                }
            }
            _booking.Add(booking);
            booking.Boat.Status = "Booked ";
            booking.OutAtSailing = true;
        }

        public List<IBooking> FindAllBooking()
        {
            List<IBooking> bookedBookings = new List<IBooking>();
            foreach (IBooking b in _booking)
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
            foreach (IBooking b in _booking)
            {
                getList.Add(b);
            }
            return getList;
        }

        public void PrintAllBooking()
        {
            foreach(IBooking b in _booking)
            {
                Console.WriteLine($"{b.No} * {b.Boat.Name} - {b.Boat.Model} : {b.Member.Name} - {b.Member.Mobile} | {b.Destination} | ({b.StartDato} - {b.EndDato})");
                Console.WriteLine();
            }

        }

        public Booking? GetBookingByNo(int no)
        {
            foreach (Booking b in _booking)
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
            IBooking bookingToBeRemoved = GetBookingByNo(no);
            if (bookingToBeRemoved != null)
            {
                _booking.Remove(bookingToBeRemoved);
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

        public List<IBooking> GetBookingListByDate(DateTime date)
        {
            List<IBooking> bookingListOfDate = new List<IBooking>();

            foreach (IBooking b in _booking)
            {
                if (b.StartDato == date)
                {
                    bookingListOfDate.Add(b);
                }
            }
            return bookingListOfDate;
        }

        public void DeleteSameBookingTime(DateTime startTime, DateTime endTime)
        {
            List<IBooking> testList = _booking;
            foreach (IBooking b in _booking)
            {
                if (b.StartDato.Hour <= startTime.Hour && b.EndDato.Hour >= startTime.Hour)
                {
                    testList.Add(b);
                }
                else 
                {
                    throw new BookingTimeInAnotherBooking("Båden er alderade booket inde for den tid :(");
                }

            }
        }
        #endregion

    }
}
