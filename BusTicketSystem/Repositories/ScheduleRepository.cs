using BusTicketSystem.Interface;
using BusTicketSystem.Models;

namespace BusTicketSystem.Repositories;
public class ScheduleRepository : IRepository<Schedule>
{
    private readonly Dictionary<string, Schedule> _schedules = new();

    // Add()
    public void Add(Schedule schedule)
    {
        _schedules[schedule.ScheduleId] = schedule;
    }

    // GetById()
    public Schedule? GetById(string id)
    {
        return _schedules.TryGetValue(id, out var schedule) ? schedule : null;
    }

    // GetAll()
    public IEnumerable<Schedule> GetAll()=>_schedules.Values;

    // Contains()
    public bool Contains(string id)
    {
        return _schedules.ContainsKey(id);
    }

}

