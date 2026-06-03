using BusTicketSystem.Interface;
using BusTicketSystem.Models;

namespace BusTicketSystem.Repositories;
public class BusRepository : IRepository<Bus>
{
    private readonly Dictionary<string, Bus> _buses = new();

    // Add()
    public void Add(Bus bus)
    {
        _buses[bus.BusId] = bus;
    }

    // GetById()
    public Bus? GetById(string id)
    {
        return _buses.TryGetValue(id, out var bus) ? bus : null;
    }

    // GetAll()
    public IEnumerable<Bus> GetAll()=>_buses.Values;

    // Contains()
    public bool Contains(string id)
    {
        return _buses.ContainsKey(id);
    }

}

