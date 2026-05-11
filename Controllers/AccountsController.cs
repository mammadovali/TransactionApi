using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TransactionApi.Business.Commands.Account.CreateAccount;
using TransactionApi.Business.Commands.Account.UpdateAccountStatus;
using TransactionApi.Business.Common.Exceptions;
using TransactionApi.Business.Common.Models;
using TransactionApi.Business.Queries.Account.GetAccountById;
using TransactionApi.Business.Queries.Account.GetAccountTransactions;

namespace TransactionApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AccountsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public Task<IActionResult> Create([FromBody] CreateAccountCommand command, CancellationToken cancellationToken)
        {
            return ExecuteRequestAsync(() => _mediator.Send(command, cancellationToken), StatusCodes.Status201Created);
        }

        [HttpGet("{id:int}")]
        public Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            return ExecuteRequestAsync(() => _mediator.Send(new GetAccountByIdQuery(id), cancellationToken), StatusCodes.Status200OK);
        }

        [HttpGet("{id:int}/transactions")]
        public Task<IActionResult> GetTransactions(
            int id,
            [FromQuery] GetAccountTransactionsQuery query,
            CancellationToken cancellationToken)
        {
            query.AccountId = id;
            return ExecuteRequestAsync(() => _mediator.Send(query, cancellationToken), StatusCodes.Status200OK);
        }

        [HttpPatch("{id:int}/status")]
        public Task<IActionResult> UpdateStatus(
            int id,
            [FromBody] UpdateAccountStatusCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            return ExecuteRequestAsync(() => _mediator.Send(command, cancellationToken), StatusCodes.Status200OK);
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
