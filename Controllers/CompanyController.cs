using MediatR;
using Microsoft.AspNetCore.Mvc;
using Payments.Application.Companies.Create;
using Payments.Application.Companies.DTOs;

namespace Payments.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CompanyController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<ActionResult<CreateCompanyResponse>> CreateCompany ([FromBody] NewUserRequest request)
        {
            var response = await _mediator.Send(new CreateCompanyRequest(request.Name, request.Document));

            return CreatedAtAction(nameof(CreateCompany), new { id = response.Id }, response);
        }
    }
}
