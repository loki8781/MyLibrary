using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MyLibrary.Application.Command.LoanManagement;
using MyLibrary.Application.DTOs.LoanManagement;
using MyLibrary.Application.Queries.LoanManagement;


namespace MyLibrary.Application.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoansController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<LoansController> _logger;

        public LoansController(IMediator mediator, ILogger<LoansController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }


        [HttpPost("")]
        public async Task<IActionResult> CreateLoan([FromBody] AddLoanInputDTO inputDto)
        {
            var command = new AddLoanCommand
            {
                InputDTO = inputDto
            };

            var result = await _mediator.Send(command);

            if (result.IsFailure)
            {
                _logger.LogError("[CreateLoan] {Error}", result.Error);
                ModelState.AddModelError("Error", result.Error);
                return ValidationProblem();
            }

            return Ok(new
            {
                LoanId = result.Value,
                Message = "Loan created successfully."
            });
        }


        [HttpGet("{loanId:long}")]
        public async Task<IActionResult> GetLoanById(long loanId)
        {
            var query = new GetLoanDetailQuery
            {
                LoanId = loanId
            };

            var result = await _mediator.Send(query);

            if (result.IsFailure)
            {
                _logger.LogError("[GetLoanById] {Error}", result.Error);
                ModelState.AddModelError("Error", result.Error);
                return ValidationProblem();
            }

            return Ok(result.Value);
        }

        [HttpGet("")]
        public async Task<IActionResult> GetLoans()
        {
            var query = new GetLoanListQuery();

            var result = await _mediator.Send(query);

            if (result.IsFailure)
            {
                _logger.LogError("[GetLoans] {Error}", result.Error);
                ModelState.AddModelError("Error", result.Error);
                return ValidationProblem();
            }

            return Ok(result.Value);
        }


        [HttpPut("{loanId:long}/return")]
        public async Task<IActionResult> ReturnLoan(long loanId)
        {
            var command = new ReturnLoanCommand
            {
                LoanId = loanId
            };

            var result = await _mediator.Send(command);

            if (result.IsFailure)
            {
                _logger.LogError("[ReturnLoan] {Error}", result.Error);
                ModelState.AddModelError("Error", result.Error);
                return ValidationProblem();
            }

            return Ok(new
            {
                LoanId = result.Value,
                Message = "Loan marked as returned."
            });
        }


        [HttpDelete("{loanId:long}")]
        public async Task<IActionResult> DeleteLoan(long loanId)
        {
            var command = new DeleteLoanCommand
            {
                LoanId = loanId
            };

            var result = await _mediator.Send(command);

            if (result.IsFailure)
            {
                _logger.LogError("[DeleteLoan] {Error}", result.Error);
                ModelState.AddModelError("Error", result.Error);
                return ValidationProblem();
            }

            return Ok(new
            {
                LoanId = loanId,
                Message = "Loan deleted successfully."
            });
        }
    }
}
