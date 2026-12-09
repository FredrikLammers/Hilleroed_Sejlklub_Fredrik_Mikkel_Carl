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

        private List<IBoat> _toBeRepairList;

        private List<IBoat> _fixedBoatList;

        #endregion

        #region Constructor
        public Boat(string name, string model,int buildYear, double hight, double length, double wide, double weight,string status,BoatType boatType)
        {
            Name = name;
            Model = model;
            BuildYear = buildYear;
            TheBoatType = boatType;
            Hight = hight;
            Length = length;
            Wide = wide;
            Weight = weight;
            Status = status;

            No = ++_counter;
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
        public int No
        {
            get { return _no; }
            set { _no = value; }
        }
        public string Status { get; set; }
        
        public BoatType TheBoatType { get; set; }

        #endregion

        #region Method
        public override string ToString()
        {
            return $"{No} * {Name} - {Status} | Model: {Model} | (Højde: {Hight}, Længte: {Length}, Bredde: {Wide}, Vægt: {Weight})  Bygget: {BuildYear}";
        }
        #endregion

    }
}
