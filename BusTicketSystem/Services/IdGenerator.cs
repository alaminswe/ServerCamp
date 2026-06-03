using BusTicketSystem.Interface.Service;

namespace BusTicketSystem.Service;

public class IdGenerator : IIdGenerator
{
    private int _userCounter = 1;
    private int _busCounter = 1;
    private int _scheduleCounter = 1;
    private int _ticketCounter = 1;
    private int _invoiceCounter = 1;

    public string GenerateUserId()
    {
        return $"USR-{_userCounter++:D3}";
    }

    public string GenerateBusId()
    {
        return $"BUS-{_busCounter++:D3}";
    }

    public string GenerateScheduleId()
    {
        return $"SCH-{_scheduleCounter++:D3}";
    }

    public string GenerateTicketId()
    {
        return $"TKT-{_ticketCounter++:D3}";
    }

    public string GenerateInvoiceId()
    {
        return $"INV-{_invoiceCounter++:D3}";
    }
}