using SailClubLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Models
{
    public class Booking : IBooking
    {

        #region Instant Field
        private int _no;
        private static int _counter = 0;
        #endregion

        #region Constructor
        public Booking(Member member, Boat boat,DateTime startDato,DateTime endDato, bool outAtSailing, string destination)
        {
            StartDato = startDato;
            EndDato = endDato;
            OutAtSailing = outAtSailing;
            Boat = boat;
            Member = member;
            Destination = destination;
            No = ++_counter;
        }
        #endregion

        #region Properties
        public DateTime StartDato { get; set; }
        public DateTime EndDato { get; set; }
        public bool OutAtSailing { get; set; }
        public string Destination { get; set; }
        public Member Member { get; set; }
        public Boat Boat { get; set; }
        public int No
        {
            get { return _no; }
            set { _no = value; }
        }
        #endregion

        #region Method
        public override string ToString()
        {
            return $"{No} * Medlem: {Member.Name}, Båd: {Boat.Name}, StartDato {StartDato}, SlutDato {EndDato}, Destination: {Destination}, UdeAtSejle {OutAtSailing}";
        }
        #endregion
    }
}
