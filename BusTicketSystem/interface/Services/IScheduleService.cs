using BusTicketSystem.Models;

namespace BusTicketSystem.Interface.Service;
public interface IScheduleService
{
    Schedule CreateSchedule(
        string departCity,
        string arrivalCity,
        DateTime departDateTime,
        decimal ticketPrice,
        string busId
    );
    IEnumerable<Schedule> GetAllSchedule();
    Schedule? GetScheduleById(string scheduleId);
}