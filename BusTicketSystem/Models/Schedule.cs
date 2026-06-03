namespace BusTicketSystem.Models;

public class Schedule
{
    public string ScheduleId { get; private set; }
    public string DepartureCity { get; private set; }
    public string ArrivalCity { get; private set; }
    public DateTime DepartureDateTime { get; private set; }
    public decimal TicketPrice { get; private set; }
    public Bus Bus { get; private set; }

    // Booked Seats
    private readonly HashSet<int> _bookedSeats = new();

    public Schedule(
        string scheduleId,
        string departureCity,
        string arrivalCity,
        DateTime departureDateTime,
        decimal ticketPrice,
        Bus bus)
    {
        ScheduleId = scheduleId;
        DepartureCity = departureCity;
        ArrivalCity = arrivalCity;
        DepartureDateTime = departureDateTime;
        TicketPrice = ticketPrice;
        Bus = bus;
    }

    // Check Seat Availability
    public bool IsSeatAvailable(int seatNumber)
    {
        return !_bookedSeats.Contains(seatNumber);
    }

    // Reserve Seat
    public void ReserveSeat(int seatNumber)
    {
        if (seatNumber < 1 || seatNumber > Bus.TotalSeats)
        {
            throw new ArgumentException(
                $"Seat number must be between 1 and {Bus.TotalSeats}"
            );
        }

        if (!IsSeatAvailable(seatNumber))
        {
            throw new InvalidOperationException(
                $"Seat {seatNumber} is already booked."
            );
        }

        _bookedSeats.Add(seatNumber);
    }

    // Get All Booked Seats
    public IEnumerable<int> GetBookedSeats()
    {
        return _bookedSeats;
    }

    public override string ToString()
    {
        return
            $"[{ScheduleId}] " +
            $"{DepartureCity} -> {ArrivalCity} | " +
            $"Date: {DepartureDateTime:g} | " +
            $"Fare: {TicketPrice} | " +
            $"Bus: {Bus.BusId}";
    }
}