using SailClubLibrary.Data;
using SailClubLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Models
{
    public class Repair : IRepair
    {
        
        #region Instant Field
        private static int _counter;
        private int _no;
        private double _price;
        #endregion

        #region Constructor
        public Repair(Boat boat,string description,double price)
        {
            Boat = boat;
            Description = description;
            Price = price;
            Fixed = false;

            No = ++_counter;
        }
        #endregion

        #region Properties
        public double Price
        {
            get { return Price;}
            set { _price = value;}
        }
        public string Description { get; set; }
        public bool Fixed{ get; set; }
        public Boat Boat { get; set; }
        public int No 
        {
            get { return _no; }
            set { _no = value; }
        }
        public DateTime Date { get; }
        #endregion

        #region Method
        public string ToString()
        {
            return $"{No} * {Boat.Name} - {Description}";
        }
        #endregion

    }
}
