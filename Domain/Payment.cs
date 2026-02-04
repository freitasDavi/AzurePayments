using Payments.Infrastructure.Domain;

namespace Payments.Domain
{
    public class Payment : BaseEntity
    {
        public Guid InvoiceId { get; private set; }
        public Invoice Invoice { get; private set; }

        public decimal Amount { get; private set; }
        public DateTime PaidAt { get; private set; }
        public string TransactionId { get; private set; }

        protected Payment() { }

        public Payment (Guid invoiceId, decimal amount, string transactionId)
        {
            InvoiceId = invoiceId;
            Amount = amount;
            PaidAt = DateTime.UtcNow;
            TransactionId = transactionId;
        }
    }
}
