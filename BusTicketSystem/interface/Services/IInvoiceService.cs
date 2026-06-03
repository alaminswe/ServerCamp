using BusTicketSystem.Models;

namespace BusTicketSystem.Interface.Service;
public interface IInvoiceService
{
    IEnumerable<Invoice> GetUserInvoices(string userId);

    Invoice? GetInvoiceById(string invoiceId);

    void PayInvoice(string invoiceId);
}