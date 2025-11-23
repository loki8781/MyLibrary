using MediatR;
using Microsoft.Extensions.Logging;
using MyLibrary.Application.Common;
using MyLibrary.Application.Services;

namespace MyLibrary.Application.Command.LoanManagement
{
    public class ReturnLoanCommand : IRequest<Result<long>>
    {
        public long LoanId { get; set; }
    }

    public class ReturnLoanCommandHandler : IRequestHandler<ReturnLoanCommand, Result<long>>
    {
        private readonly ILoanService _loanService;
        private readonly ILogger<ReturnLoanCommandHandler> _logger;

        public ReturnLoanCommandHandler(ILoanService loanService, ILogger<ReturnLoanCommandHandler> logger)
        {
            _loanService = loanService;
            _logger = logger;
        }

        public async Task<Result<long>> Handle(ReturnLoanCommand request, CancellationToken cancellationToken)
        {
            var result = await _loanService.ReturnLoanAsync(request.LoanId);

            if (result.IsFailure)
            {
                _logger.LogError("[ReturnLoan] {Error}", result.Error);
                return Result<long>.Failure(result.Error);
            }

            _logger.LogInformation("[ReturnLoan] Loan {LoanId} marked as returned.", result.Value);
            return Result<long>.Success(result.Value);
        }
    }
}
