using BusTicketSystem.Interface;
using BusTicketSystem.Interface.Service;
using BusTicketSystem.Models;

namespace BusTicketSystem.Service;

public class InvoiceService : IInvoiceService
{
    private readonly IRepository<Invoice> _invoiceRepository;

    public InvoiceService(IRepository<Invoice> invoiceRepository)
    {
        _invoiceRepository = invoiceRepository;
    }

    public IEnumerable<Invoice> GetUserInvoices(string userId)
    {
        return _invoiceRepository.GetAll().Where(i => i.Ticket.User.UserId == userId);
    }

    public Invoice? GetInvoiceById(string invoiceId)
    {
        return _invoiceRepository.GetById(invoiceId);
    }

    public void PayInvoice(string invoiceId)
    {
        var invoice = _invoiceRepository.GetById(invoiceId)??throw new KeyNotFoundException( $"Invoice '{invoiceId}' not found.");
        invoice.MarkAsPaid();
    }
}