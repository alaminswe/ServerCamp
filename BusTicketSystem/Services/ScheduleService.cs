using BusTicketSystem.Interface;
using BusTicketSystem.Interface.Service;
using BusTicketSystem.Models;
using BusTicketSystem.Enums;

namespace BusTicketSystem.Service;

public class ScheduleService : IScheduleService
{
    private readonly IRepository<Schedule> _scheduleRepository;

    private readonly IRepository<Bus> _busRepository;

    private readonly IIdGenerator _idGenerator;

    public ScheduleService( IRepository<Schedule> scheduleRepository, IRepository<Bus> busRepository, IIdGenerator idGenerator
    )
    {
        _scheduleRepository = scheduleRepository;
        _busRepository = busRepository;
        _idGenerator = idGenerator;
    }


    public Schedule CreateSchedule(
        string departCity,
        string arrivalCity,
        DateTime departDateTime,
        decimal ticketPrice,
        string busId
    )
    {
        var bus = _busRepository.GetById(busId) ?? throw new KeyNotFoundException($"Bus '{busId}' not found.");
        var schedule = new Schedule(
            _idGenerator.GenerateScheduleId(),
            departCity,
            arrivalCity,
            departDateTime,
            ticketPrice,
            bus
        );

        _scheduleRepository.Add(schedule);
        return schedule;
    }

    public IEnumerable<Schedule> GetAllSchedule() => _scheduleRepository.GetAll();

    public Schedule? GetScheduleById(string scheduleId) => _scheduleRepository.GetById(scheduleId);
}