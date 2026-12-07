using SailClubLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Reflection;
using System.Text;

namespace SailClubLibrary.Models
{
    public class Boat : IBoat
    {

        #region Instance Field
        private int _no;
        private static int _counter = 0;

        #endregion

        #region Constructor
        public Boat(string name, string model,int buildYear, int hight, int lenght, int wide, string motorDescription,string status)
        {
            Name = name;
            Model = model;
            BuildYear = buildYear;
            Hight = hight;
            Length = lenght;
            Wide = wide;
            MotorDescription = motorDescription;
            Status = status;

            No = _counter++;
        }
        #endregion

        #region Properties
        public string Name { get; set; }
        public string Model { get; set; }
        public int BuildYear { get; set; }
        public int Hight { get; set; }
        public int Length { get; set; }
        public int Wide { get; set; }
        public string MotorDescription { get; set; }
        public int No
        {
            get { return _no; }
            set { _no = value; }
        }
        public string Status { get; set; }
        public BoatType BoatType { get; set; }

        #endregion

        #region Method
        public string ToString()
        {
            return $"Number: {No} | Name: {Name} | Model: {Model} | Build year: {BuildYear} | Hight: {Hight} | Length {Length} | Wide: {Wide} | Motor decription: {MotorDescription}";
        }
        #endregion

    }
}
