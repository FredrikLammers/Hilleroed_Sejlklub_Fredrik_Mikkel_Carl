using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubLibrary.Models
{
    public class Blog
    {
        public Blog(string nyhder, string opdateringer )
        {
            nyhder = Nyheder;
            opdateringer = Opdateringer;
        }

        public string Nyheder { get; set; }
        public string Opdateringer { get; set; }

        public override string ToString()
        {
            return $"Nyhder {Nyheder},Opdateringer {Opdateringer}";
        }        
    }
}
