using SailClubLibrary.Interfaces;
using SailClubLibrary.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Text;

namespace SailClubLibrary.Data
{
    class EventDictionary 
    {
        static void Main()
        {
            Dictionary<string, string> eventData = new Dictionary<string, string>();
            eventData.Add("julemidda"," d. 12 maj aften");
            eventData.Add("Forkost", "d. 16 okt");
            eventData.Add("Poul følsedag", "d. 20 april");

            
            Console.WriteLine("--- Alle Events ---");
            foreach (var evtD in EventDictionary) 
            {
                Console.WriteLine($"{evtD}:");
            }
            if (EventDictionary.Containskey("koncert"))
            {
                Console.WriteLine();
            }

        }

      
         




    }
}
