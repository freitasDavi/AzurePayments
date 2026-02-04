using Payments.Domain.Enums;
using Payments.Infrastructure.Domain;

namespace Payments.Domain
{
    public class Invoice : BaseEntity
    {
        public Guid SubscriptionId { get; private set; }
        public Subscription Subscription { get; private set; }

        public decimal Amount { get; private set; }
        public DateTime DueDate { get; private set; }
        public InvoiceStatus Status { get; private set; }

        public Payments? Payment { get; private set; }
        
        protected Invoice() { }

        public Invoice (Guid subscriptionId, decimal amount, DateTime dueDate)
        {
            SubscriptionId = subscriptionId;
            Amount = amount;
            DueDate = dueDate;
            Status = InvoiceStatus.Pending;
        }

        public void MarkAsPaid()
        {
            Status = InvoiceStatus.Paid;
        }
    }
}
