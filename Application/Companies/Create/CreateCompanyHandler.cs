using MediatR;
using Payments.Domain;
using Payments.Infrastructure.DataAccess;
using Payments.Infrastructure.Exceptions.Validation;

namespace Payments.Application.Companies.Create
{
    public class CreateCompanyHandler : IRequestHandler<CreateCompanyRequest, CreateCompanyResponse>
    {
        private readonly AppDbContext _context;

        public CreateCompanyHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<CreateCompanyResponse> Handle(CreateCompanyRequest request, CancellationToken cancellationToken)
        {
            var company = Company.Create(request.Name, request.Document);

            await _context.Companies.AddAsync(company, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return new CreateCompanyResponse(company.Id);
        }
    }
}
