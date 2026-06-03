using BusTicketSystem.Enums;
using BusTicketSystem.Models;

namespace BusTicketSystem.Interface.Service;
public interface IBusService
{
    Bus AddBus(string coachNumber, BusType busType);
    IEnumerable<Bus> GetAllBuses();
    Bus? GetBusById(string busId);
}