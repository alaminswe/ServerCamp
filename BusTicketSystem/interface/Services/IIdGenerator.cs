namespace BusTicketSystem.Interface.Service;
public interface IIdGenerator
{
    string GenerateUserId();
    string GenerateBusId();

    string GenerateScheduleId();

    string GenerateTicketId();

    string GenerateInvoiceId();
}