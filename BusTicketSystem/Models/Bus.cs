namespace BusTicketSystem.Models;

using BusTicketSystem.Enums;
public class Bus
{
    public string BusId { get; private set; }
    public string CoachNumber { get; private set; }
    public BusType BusType { get; private set; }
    public int TotalSeats { get; private set; }

    public Bus(string busId, string coachNumber, BusType busType)
    {
        BusId = busId;
        CoachNumber = coachNumber;
        BusType = busType;

        TotalSeats = busType == BusType.Business ? 28 : 36;
    }

    public override string ToString()
    {
        return $"[{BusId}] Coach No: {CoachNumber} | Bus Type: {BusType} | Total Seats: {TotalSeats}";
    }
}


