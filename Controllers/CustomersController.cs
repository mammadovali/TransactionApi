using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TransactionApi.Business.Commands.Customer.RegisterCustomer;
using TransactionApi.Business.Commands.Customer.UpdateCustomer;
using TransactionApi.Business.Commands.Customer.UpdateCustomerKyc;
using TransactionApi.Business.Common.Exceptions;
using TransactionApi.Business.Common.Models;
using TransactionApi.Business.Queries.Customer.GetCustomerAccounts;
using TransactionApi.Business.Queries.Customer.GetCustomerById;

namespace TransactionApi.Controllers
{
    public class CustomersController : BaseApiController
    {
        private readonly IMediator _mediator;

        public CustomersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> RegisterCustomer([FromBody] RegisterCustomerCommand command,
            CancellationToken cancellationToken)
        {
            try
            {
                var customer = await _mediator.Send(command, cancellationToken);
                return CreatedAtAction(nameof(GetCustomerById), new { id = customer.Id }, customer);
            }
            catch (ConflictException ex)
            {
                return Conflict(new { message = ex.Message });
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
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetCustomerById(int id, CancellationToken cancellationToken)
        {
            try
            {
                var customer = await _mediator.Send(new GetCustomerByIdQuery(id), cancellationToken);
                return Ok(customer);
            }
            catch (NotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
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
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateCustomer(
            int id,
            [FromBody] UpdateCustomerCommand command,
            CancellationToken cancellationToken)
        {
            try
            {
                command.Id = id;
                var customer = await _mediator.Send(command, cancellationToken);
                return Ok(customer);
            }
            catch (NotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ConflictException ex)
            {
                return Conflict(new { message = ex.Message });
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
        }

        [HttpGet("{id:int}/accounts")]
        public async Task<IActionResult> GetCustomerAccounts(int id, CancellationToken cancellationToken)
        {
            try
            {
                var accounts = await _mediator.Send(new GetCustomerAccountsQuery(id), cancellationToken);
                return Ok(accounts);
            }
            catch (NotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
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
        }

        [HttpPatch("{id:int}/kyc")]
        public async Task<IActionResult> UpdateCustomerKyc(
            int id,
            [FromBody] UpdateCustomerKycCommand command,
            CancellationToken cancellationToken)
        {
            try
            {
                command.Id = id;
                var customer = await _mediator.Send(command, cancellationToken);
                return Ok(customer);
            }
            catch (NotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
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
        }
    }
}
