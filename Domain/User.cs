using Payments.Infrastructure.Domain;

namespace Payments.Domain
{
    public class User : BaseEntity
    {
        public Guid CompanyId { get; private set; }
        public Company Company { get; private set; }

        public string Name { get; private set; }    
        public string Email { get; private set; }
        public bool IsAdmin { get; private set; }

        protected User() { }

        public User(Guid companyId, string name, string email, bool isAdmin)
        {
            CompanyId = companyId;
            Name = name;
            Email = email;
            IsAdmin = isAdmin;
        }
    }
}
