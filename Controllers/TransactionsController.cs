using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TransactionApi.Business.Commands.Transaction.DepositFunds;
using TransactionApi.Business.Commands.Transaction.TransferFunds;
using TransactionApi.Business.Commands.Transaction.WithdrawFunds;
using TransactionApi.Business.Common.Exceptions;
using TransactionApi.Business.Common.Models;
using TransactionApi.Business.Queries.Transaction.GetTransactionByReference;
using TransactionApi.Business.Queries.Transaction.GetTransactionHistory;

namespace TransactionApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TransactionsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("transfer")]
        public Task<IActionResult> Transfer([FromBody] TransferFundsCommand command, CancellationToken cancellationToken)
        {
            return ExecuteRequestAsync(() => _mediator.Send(command, cancellationToken), StatusCodes.Status200OK);
        }

        [HttpPost("deposit")]
        public Task<IActionResult> Deposit([FromBody] DepositFundsCommand command, CancellationToken cancellationToken)
        {
            return ExecuteRequestAsync(() => _mediator.Send(command, cancellationToken), StatusCodes.Status200OK);
        }

        [HttpPost("withdraw")]
        public Task<IActionResult> Withdraw([FromBody] WithdrawFundsCommand command, CancellationToken cancellationToken)
        {
            return ExecuteRequestAsync(() => _mediator.Send(command, cancellationToken), StatusCodes.Status200OK);
        }

        [HttpGet("history")]
        public Task<IActionResult> GetHistory([FromQuery] GetTransactionHistoryQuery query, CancellationToken cancellationToken)
        {
            return ExecuteRequestAsync(() => _mediator.Send(query, cancellationToken), StatusCodes.Status200OK);
        }

        [HttpGet("{reference}")]
        public Task<IActionResult> GetByReference(string reference, CancellationToken cancellationToken)
        {
            return ExecuteRequestAsync(
                () => _mediator.Send(new GetTransactionByReferenceQuery(reference), cancellationToken),
                StatusCodes.Status200OK);
        }

        private async Task<IActionResult> ExecuteRequestAsync<TResponse>(
            Func<Task<TResponse>> action,
            int successStatusCode)
        {
            try
            {
                var result = await action();
                return StatusCode(successStatusCode, result);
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
