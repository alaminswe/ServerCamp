using BusTicketSystem.Interface;
using BusTicketSystem.Interface.Service;
using BusTicketSystem.Models;

namespace BusTicketSystem.Service;

public class TicketService : ITicketService
{
    private readonly IRepository<Ticket> _ticketRepository;
    private readonly IRepository<User> _userRepository;
    private readonly IRepository<Schedule> _scheduleRepository;
    private readonly IRepository<Invoice> _invoiceRepository;
    private readonly IIdGenerator _idGenerator;

    public TicketService(
        IRepository<Ticket> ticketRepository,
        IRepository<User> userRepository,
        IRepository<Schedule> scheduleRepository,
        IRepository<Invoice> invoiceRepository,
        IIdGenerator idGenerator)
    {
        _ticketRepository = ticketRepository;
        _userRepository = userRepository;
        _scheduleRepository = scheduleRepository;
        _invoiceRepository = invoiceRepository;
        _idGenerator = idGenerator;
    }

    public Ticket BookTicket(string userId, string scheduleId, int seatNumber)
    {
        var user = _userRepository.GetById(userId) ?? throw new KeyNotFoundException($"User '{userId}' not found.");

        var schedule = _scheduleRepository.GetById(scheduleId) ?? throw new KeyNotFoundException($"Schedule '{scheduleId}' not found.");

        if (!schedule.IsSeatAvailable(seatNumber))
        {
            throw new InvalidOperationException($"Seat {seatNumber} is already booked.");
        }

        schedule.ReserveSeat(seatNumber);

        var ticket = new Ticket(_idGenerator.GenerateTicketId(), user, schedule, seatNumber);
        _ticketRepository.Add(ticket);

        var invoice = new Invoice(_idGenerator.GenerateInvoiceId(), ticket, schedule.TicketPrice);

        _invoiceRepository.Add(invoice);

        return ticket;
    }

    public IEnumerable<Ticket> GetAllTickets()
    {
        return _ticketRepository.GetAll();
    }

    public Ticket? GetTicketById(string ticketId)
    {
        return _ticketRepository.GetById(ticketId);
    }

    //
    public IEnumerable<Ticket> GetUserTickets(
    string userId)
    {
        return _ticketRepository
            .GetAll()
            .Where(t => t.User.UserId == userId);
    }
}