using BusTicketSystem.Models;

namespace BusTicketSystem.Interface.Service;

public interface ITicketService
{
    Ticket BookTicket(
        string userId,
        string scheduleId,
        int seatNumber
    );

    IEnumerable<Ticket> GetAllTickets();

    Ticket? GetTicketById(string ticketId);

    IEnumerable<Ticket> GetUserTickets( string userId);
}