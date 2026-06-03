using BusTicketSystem.Interface;
using BusTicketSystem.Models;

namespace BusTicketSystem.Repositories;
public class TicketRepository : IRepository<Ticket>
{
    private readonly Dictionary<string, Ticket> _tickets = new();

    // Add()
    public void Add(Ticket ticket)
    {
        _tickets[ticket.TicketId] = ticket;
    }

    // GetById()
    public Ticket? GetById(string id)
    {
        return _tickets.TryGetValue(id, out var ticket) ? ticket : null;
    }

    // GetAll()
    public IEnumerable<Ticket> GetAll()=>_tickets.Values;

    // Contains()
    public bool Contains(string id)
    {
        return _tickets.ContainsKey(id);
    }

}

