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
        private Dictionary<string, IMember> _members;
        public int Count { get; set; }

        public MemberRepository()
        {
            _members = MockData.MemberData;
        }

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
                Console.WriteLine($"Name: {m.Name} Mobile: {m.Mobile} Adress: {m.Adress} BirthYear: {m.BirthYear}.");
                Console.WriteLine();
            }
        }
    }
}
