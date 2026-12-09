using SailClubLibrary.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Models
{
    public class Repair
    {

        #region Instant Field

        private static int _counter;
        private int _no;
        private double _price;
        #endregion


        #region Constructor
        public Repair(Boat boat,string description,double price,bool fix)
        {
            Boat = boat;
            Description = description;
            Price = price;
            Fixed = fix;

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
        #endregion

        #region Method
        public double CalculateRepairPirce()
        {
            if (Fixed == true)
            {
                return Price = 250;
            }
            return Price = 0;
        }

        public string ToString()
        {
            return $"{No} * {Boat.Name} - {Description}";
        }

        #endregion




    }
}
