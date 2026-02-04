using Payments.Domain.VOs;
using Payments.Infrastructure.Domain;
using Payments.Infrastructure.Exceptions.Domain;
using System.Text.RegularExpressions;

namespace Payments.Domain
{
    public class Company : BaseEntity
    {
        public string Name { get; private set; }
        public Document Document { get; private set; }
        public bool IsActive { get; private set; }

        public ICollection<User> Users { get; private set; } = new List<User>();
        public ICollection<Subscription> Subscriptions { get; private set; } = new List<Subscription>();

        protected Company() { }

        protected Company (string name, Document document)
        {
            Name = name;
            Document = document;
        }

        public static Company Create (string name, string document)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Company name is required");

            var companyDocument = Document.Create(document);

            var company = new Company(name, companyDocument);

            company.Activate();

            return company;
        }

        private void Activate ()
        {
            IsActive = true;
        }
    }
}
