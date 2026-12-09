using SailClubLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Models
{
    public class Member : IMember
    {
        #region Instance Fields
        private int _birthYear;
        #endregion

        #region Construktor
        public Member(string name, string mobile, string adress, int birthYear, MemberRole roleType)
        {
            Name = name;
            Mobile = mobile;
            Adress = adress;
            BirthYear = birthYear;
            RoleType = roleType;
        }
        #endregion

        #region Properties
        public string Name { get; set; }
        public string Mobile { get; set; }
        public string Adress { get; set; }
        public int BirthYear 
        { 
            get { return _birthYear; } 
            set { _birthYear = value; }
        }
        public MemberRole RoleType { get; set; }
        #endregion

        #region Methods
        public override string ToString()
        {
            return $"Name: {Name} Tlf: {Mobile} Adress: {Adress} BirthYear: {BirthYear}";
        }
        #endregion
    }
}
