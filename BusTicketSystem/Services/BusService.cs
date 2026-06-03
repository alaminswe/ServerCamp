using BusTicketSystem.Interface;
using BusTicketSystem.Interface.Service;
using BusTicketSystem.Models;
using BusTicketSystem.Enums;

namespace BusTicketSystem.Service;

public class BusService : IBusService
{
    private readonly IRepository<Bus> _busRepository;

    private readonly IIdGenerator _idGenerator;

    public BusService( IRepository<Bus> busRepository, IIdGenerator idGenerator)
    {
        _busRepository = busRepository;
        _idGenerator = idGenerator;
    }

    public Bus AddBus(string coachNumber, BusType busType)
    {
        var bus = new Bus(_idGenerator.GenerateBusId(),coachNumber, busType);
        _busRepository.Add(bus);
        return bus;
    }
    public IEnumerable<Bus> GetAllBuses()
    {
        return _busRepository.GetAll();
    }
    public Bus? GetBusById(string busId)
    {
        return _busRepository.GetById(busId);
    }
}