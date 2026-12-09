using SailClubLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Interfaces
{
    public interface IMemberRepository
    {
        #region Property
        int Count { get; }
        #endregion

        #region Methods
        void AddMember(IMember member);
        //List<IMedlem> GetAll();
        IMember GetMemberByMobile(string mobile);
        void RemoveMember(string mobile);
        void PrintAllMembers();

        List<IMember> CommitteeList(MemberRole roleType);
        void MemberList();


        #endregion
    }
}
