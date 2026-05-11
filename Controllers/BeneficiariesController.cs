using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TransactionApi.Business.Commands.Beneficiary.CreateBeneficiary;
using TransactionApi.Business.Commands.Beneficiary.DeleteBeneficiary;
using TransactionApi.Business.Common.Exceptions;
using TransactionApi.Business.Common.Models;
using TransactionApi.Business.Queries.Beneficiary.GetCustomerBeneficiaries;

namespace TransactionApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BeneficiariesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BeneficiariesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public Task<IActionResult> Create([FromBody] CreateBeneficiaryCommand command, CancellationToken cancellationToken)
        {
            return ExecuteRequestAsync(() => _mediator.Send(command, cancellationToken), StatusCodes.Status201Created);
        }

        [HttpGet("/api/customers/{customerId:int}/beneficiaries")]
        public Task<IActionResult> GetCustomerBeneficiaries(int customerId, CancellationToken cancellationToken)
        {
            return ExecuteRequestAsync(
                () => _mediator.Send(new GetCustomerBeneficiariesQuery(customerId), cancellationToken),
                StatusCodes.Status200OK);
        }

        [HttpDelete("{id:int}")]
        public Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            return ExecuteRequestAsync(
                async () =>
                {
                    await _mediator.Send(new DeleteBeneficiaryCommand(id), cancellationToken);
                    return true;
                },
                StatusCodes.Status200OK);
        }

        private async Task<IActionResult> ExecuteRequestAsync<TResponse>(Func<Task<TResponse>> action, int successStatusCode)
        {
            try
            {
                var result = await action();

                if (successStatusCode == StatusCodes.Status201Created)
                {
                    return StatusCode(successStatusCode, result);
                }

                return Ok(result);
            }
            catch (ValidationException ex)
            {
                return BadRequest(new ValidationErrorResponse
                {
                    Errors = ex.Errors
                        .GroupBy(x => x.PropertyName)
                        .ToDictionary(x => x.Key, x => x.Select(e => e.ErrorMessage).Distinct().ToArray())
                });
            }
            catch (NotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ConflictException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (BusinessRuleException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
