using Payments.Domain.Enums;
using Payments.Infrastructure.Domain;

namespace Payments.Domain
{
    public class Subscription : BaseEntity
    {
        public Guid CompanyId { get; private set; }
        public Company Company { get; private set; }

        public Guid PlanId { get; private set; }
        public Plan Plan { get; private set; }

        public SubscriptionStatus Status { get; private set; }
        public DateTime StartDate { get; private set; }
        public DateTime? EndDate { get; private set; }

        public ICollection<Invoice> Invoices { get; private set; } = new List<Invoice>();

        protected Subscription() { }

        public Subscription (Guid companyId, Guid planId)
        {
            CompanyId = companyId;
            PlanId = planId;
            StartDate = DateTime.UtcNow;
            Status = SubscriptionStatus.Active;
        }

        public void Cancel ()
        {
            Status = SubscriptionStatus.Canceled;
            EndDate = DateTime.UtcNow;
        }
    }
}
