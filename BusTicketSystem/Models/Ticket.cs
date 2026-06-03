namespace BusTicketSystem.Models;

public class Ticket
{
    public string TicketId { get; private set; }
    public User User { get; private set; }
    public Schedule Schedule { get; private set; }
    public int SeatNumber { get; private set; }
    public DateTime BookingDate { get; private set; }

    public Ticket(
        string ticketId,
        User user,
        Schedule schedule,
        int seatNumber)
    {
        TicketId = ticketId;
        User = user;
        Schedule = schedule;
        SeatNumber = seatNumber;
        BookingDate = DateTime.Now;
    }

    public override string ToString()
    {
        return
            $"[{TicketId}] " +
            $"{User.FullName} | " +
            $"Route: {Schedule.DepartureCity} -> {Schedule.ArrivalCity} | " +
            $"Seat: {SeatNumber}";
    }
}