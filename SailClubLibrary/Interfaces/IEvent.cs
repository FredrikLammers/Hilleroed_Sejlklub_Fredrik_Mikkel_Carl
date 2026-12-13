

namespace SailClubLibrary.Interfaces
{
    public interface IEvent
    {
        string Date { get; set; }
        int MaxParticipants { get; set; }
        string Description { get; set; }
        int Number { get; set; }

        string ToString();

    }
}