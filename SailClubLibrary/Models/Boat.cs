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
        public Boat(string name, string model,int buildYear, double hight, double lenght, double wide, double weight, string motorDescription,string status,BoatType boatType)
        {
            Name = name;
            Model = model;
            BuildYear = buildYear;
            Hight = hight;
            Length = lenght;
            Wide = wide;
            MotorDescription = motorDescription;
            Status = status;
            Weight = weight;
            TheBoatType = boatType;

            No = _counter++;
        }
        #endregion

        #region Properties
        public string Name { get; set; }
        public string Model { get; set; }
        public int BuildYear { get; set; }
        public double Hight { get; set; }
        public double Length { get; set; }
        public double Wide { get; set; }
        public double Weight { get; set; }
        public string MotorDescription { get; set; }
        public int No
        {
            get { return _no; }
            set { _no = value; }
        }
        public string Status { get; set; }
        public BoatType TheBoatType { get; set; }

        #endregion

        #region Method
        public string ToString()
        {
            return $"Number: {No} | Name: {Name} | Model: {Model} | Build year: {BuildYear} | Hight: {Hight} | Length {Length} | Wide: {Wide} | Motor decription: {MotorDescription}";
        }
        #endregion

    }
}
