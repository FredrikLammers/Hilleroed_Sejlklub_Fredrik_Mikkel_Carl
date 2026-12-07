using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Interfaces
{
    public interface IMemberRepository
    {
        int Count { get; }

        void AddMember(IMember member);
        //List<IMedlem> GetAll();
        IMember GetMemberByMobile(string mobile);
        void RemoveMember(string mobile);
        void PrintAllMembers();
    }
}
