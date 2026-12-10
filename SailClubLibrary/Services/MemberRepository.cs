using SailClubLibrary.Data;
using SailClubLibrary.Interfaces;
using SailClubLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Services
{
    public class MemberRepository : IMemberRepository
    {
        #region Instance Fields
        private Dictionary<string, IMember> _members;
        #endregion

        #region Properties
        public int Count { get { return _members.Count; } }
        #endregion

        #region Construktor
        public MemberRepository()
        {
            _members = MockData.MemberData;
        }
        #endregion

        #region Methods
        public void AddMember(IMember member)
        {
            if(GetMemberByMobile(member.Mobile) == null)
            {
                _members.Add(member.Mobile, member);
            }
        }

        public IMember GetMemberByMobile(string mobile)
        {
            if(_members.ContainsKey(mobile))
            {
                return _members[mobile];
            }
            return null;
        }

        public void RemoveMember(string mobile)
        {
            if(_members.ContainsKey(mobile))
            {
                _members.Remove(mobile);
            }
        }

        public void PrintAllMembers()
        {
            foreach(IMember m in _members.Values)
            {
                Console.WriteLine();
                Console.WriteLine(m.ToString());
            }
        }

        public List<IMember> CommitteeList(MemberRole roleType)
        {
            List<IMember> rTypeList = new List<IMember>();
            foreach(IMember m in _members.Values)
            {
                if(m.RoleType == roleType)
                {
                    rTypeList.Add(m);
                }
            }
            return rTypeList;
        }

        public void PrintMembersByRole(string type, MemberRole roleType)
        {
            List<IMember> list = CommitteeList(roleType);
            Console.WriteLine();
            Console.WriteLine($"{type}:");
            Console.WriteLine();
            foreach (IMember p in list)
            {
                Console.WriteLine(p.ToString());
                Console.WriteLine();
            }
        }

        public void MemberList()
        {
            Console.WriteLine("--------------- Klub-medlemmer ---------------");
            PrintMembersByRole("Medlem", MemberRole.Member);
            Console.WriteLine("-------------- Klub-bestyrelse --------------");
            PrintMembersByRole("Formand", MemberRole.Formand);
            PrintMembersByRole("Næstformand", MemberRole.Næstformand);
            PrintMembersByRole("Kasserer", MemberRole.Kasserer);
            PrintMembersByRole("Sekretær", MemberRole.Sekretær);
            Console.WriteLine("-----------------------------------------------------");
        }


        #endregion

    }
}
