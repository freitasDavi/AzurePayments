using MediatR;

namespace Payments.Application.Companies.Create
{
    public record CreateCompanyRequest(string Name, string Document) : IRequest<CreateCompanyResponse>;

    public record CreateCompanyResponse (Guid Id);
}
