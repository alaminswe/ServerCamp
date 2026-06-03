using BusTicketSystem.Interface;
using BusTicketSystem.Models;

namespace BusTicketSystem.Repositories;
public class InvoiceRepository : IRepository<Invoice>
{
    private readonly Dictionary<string, Invoice> _invoices = new();

    // Add()
    public void Add(Invoice invoice)
    {
        _invoices[invoice.InvoiceId] = invoice;
    }

    // GetById()
    public Invoice? GetById(string id)
    {
        return _invoices.TryGetValue(id, out var bus) ? bus : null;
    }

    // GetAll()
    public IEnumerable<Invoice> GetAll() => _invoices.Values;

    // Contains()
    public bool Contains(string id)
    {
        return _invoices.ContainsKey(id);
    }

}

