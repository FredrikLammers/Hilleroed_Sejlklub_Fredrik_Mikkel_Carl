

namespace SailClubLibrary.Interfaces
{
    public interface IEvent
    {
        string Date { get; set; }
        int MaxDeltager { get; set; }
        string Description { get; set; }

        string ToString();

    }
}