

namespace SailClubLibrary.Interfaces
{
    public interface IEvent
    {
        string Date { get; set; }
        int Antaldeltager { get; set; }
        string Beskrivelse { get; set; }

        string ToString();

    }
}