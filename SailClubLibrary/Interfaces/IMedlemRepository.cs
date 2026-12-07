using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Interfaces
{
    public interface IMedlemRepository
    {
        int Count { get; }

        void AddMedlem(IMedlem medlem);
        //List<IMedlem> GetAll();
        IMedlem GetMedlemByMobile(string mobile);
        void RemoveMedlem(string mobile);
        void PrintAllMedlemmer();
    }
}
