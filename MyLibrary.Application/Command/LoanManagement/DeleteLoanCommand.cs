using MediatR;
using Microsoft.Extensions.Logging;
using MyLibrary.Application.Common;
using MyLibrary.Application.Services;

namespace MyLibrary.Application.Command.LoanManagement
{
    public class DeleteLoanCommand : IRequest<Result>
    {
        public long LoanId { get; set; }
    }

    public class DeleteLoanCommandHandler : IRequestHandler<DeleteLoanCommand, Result>
    {
        private readonly ILoanService _loanService;
        private readonly ILogger<DeleteLoanCommandHandler> _logger;

        public DeleteLoanCommandHandler(ILoanService loanService, ILogger<DeleteLoanCommandHandler> logger)
        {
            _loanService = loanService;
            _logger = logger;
        }

        public async Task<Result> Handle(DeleteLoanCommand request, CancellationToken cancellationToken)
        {
            var result = await _loanService.DeleteLoanAsync(request.LoanId);

            if (result.IsFailure)
            {
                _logger.LogError("[DeleteLoan] {Error}", result.Error);
                return Result.Failure(result.Error);
            }

            _logger.LogInformation("[DeleteLoan] Loan {LoanId} deleted.", request.LoanId);
            return Result.Success();
        }
    }
}
