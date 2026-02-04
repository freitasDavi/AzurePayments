using Payments.Infrastructure.Domain;

namespace Payments.Domain
{
    public class Company : BaseEntity
    {
        public string Name { get; private set; }
        public string Document { get; private set; } // CNPJ / Tax Id
        public bool IsActive { get; private set; }

        public ICollection<User> Users { get; private set; } = new List<User>();
        public ICollection<Subscription> Subscriptions { get; private set; } = new List<Subscription>();

        protected Company() { }

        public Company (string name, string document)
        {
            Name = name;
            Document = document;
            IsActive = true;
        }
    }
}
