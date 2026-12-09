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
        IMember GetMemberByMobile(string mobile);
        void RemoveMember(string mobile);
        void PrintAllMembers();
        void PrintMembersByRole(string type, MemberRole roleType);
        List<IMember> CommitteeList(MemberRole roleType);
        void MemberList();
        #endregion
    }
}
