using Payments.Infrastructure.Domain;

namespace Payments.Domain
{
    public class Plan : BaseEntity
    {
        public string Name { get; private set; }
        public decimal MonthlyPrice { get; private set; }
        public int MaxUsers { get; private set; }
        public bool IsActive { get; private set; } 

        protected Plan() { }

        public Plan(string name, decimal monthlyPrice, int maxUsers)
        {
            Name = name;
            MonthlyPrice = monthlyPrice;
            MaxUsers = maxUsers;
            IsActive = true;
        }
    }
}
