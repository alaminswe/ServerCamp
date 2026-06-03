namespace BusTicketSystem.Models;

using BusTicketSystem.Enums;

public class Invoice
{
    public string InvoiceId { get; private set; }
    public Ticket Ticket { get; private set; }
    // public string UserId => Ticket.User.UserId;
    public decimal AmountDue { get; private set; }
    public DateTime GenerationDate { get; private set; }
    public PaymentStatus Status { get; private set; }

    public Invoice(
        string invoiceId,
        Ticket ticket,
        decimal amountDue)
    {
        InvoiceId = invoiceId;
        Ticket = ticket;
        AmountDue = amountDue;
        GenerationDate = DateTime.Now;
        Status = PaymentStatus.Unpaid;
    }

    public void MarkAsPaid()
    {
        Status = PaymentStatus.Paid;
    }

    public override string ToString()
    {
        return $"[{InvoiceId}] Amount: {AmountDue} | Status: {Status}";
    }

}