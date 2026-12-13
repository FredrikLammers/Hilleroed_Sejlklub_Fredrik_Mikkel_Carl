using SailClubLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Models
{
    public class Booking : IBooking
    {

        private int _no;
        private static int _counter = 0;

        public Booking(Member member, Boat boat,string startDato,string slutDato, bool udeAtSejle)
        {
            StartDato = slutDato;
            SlutDato = slutDato;
            UdeAtSejle = udeAtSejle;
            Boat = boat;
            Member = member;
            bookingNumber = ++_counter;
        }

        public string StartDato { get; set; }
        public string SlutDato { get; set; }
        public bool UdeAtSejle { get; set; }
        public string Destination { get; set; }
        public Member Member { get; set; }
        public Boat Boat { get; set; }
        public int bookingNumber
        {
            get { return _no; }
            set { _no = value; }
        }

        public override string ToString()
        {
            return $"{bookingNumber} * Medlem: {Member.Name}, Båd: {Boat.Name}, StartDato {StartDato}, SlutDato {SlutDato}, Destination: {Destination}, UdeAtSejle {UdeAtSejle}";
        }

    }
}
