using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MyLibrary.Application.Common;
using MyLibrary.Application.DTOs.LoanManagement;
using MyLibrary.Application.Services;
using MyLibrary.Domain.Entities;


namespace MyLibrary.Application.Command.LoanManagement
{
    public class AddLoanCommand : IRequest<Result<long>>
    {
        public AddLoanInputDTO InputDTO { get; set; } = null!;
    }

    public class CreateLoanCommandHandler : IRequestHandler<AddLoanCommand, Result<long>>
    {
        private readonly ILoanService _loanService;
        private readonly IMemberService _memberService;
        private readonly IBookService _bookService;
        private readonly ILogger<CreateLoanCommandHandler> _logger;

        public CreateLoanCommandHandler(ILoanService loanService,IMemberService memberService,IBookService bookService, ILogger<CreateLoanCommandHandler> logger)
        {
            _loanService = loanService;
            _memberService = memberService;
            _bookService = bookService;
            _logger = logger;
        }

        public async Task<Result<long>> Handle(AddLoanCommand request, CancellationToken cancellationToken)
        {
            var dto = request.InputDTO;

            if (dto == null)
                return Result<long>.Failure("Request body cannot be empty.");

            if (dto.BookId <= 0)
                return Result<long>.Failure("BookId is required.");

            if (dto.MemberId <= 0)
                return Result<long>.Failure("MemberId is required.");

            var book = await _bookService.GetByIdAsync(request.InputDTO.BookId);
            if (book == null)
                return Result<long>.Failure("Book not found.");

            var member = await _memberService.GetByIdAsync(request.InputDTO.MemberId);
            if (member == null)
                return Result<long>.Failure("Member not found.");

            if (book.AvailableCopies <= 0)
                return Result<long>.Failure("No available copies for this book.");

            var loanDate = DateTime.UtcNow;
            var dueDate = DateTime.UtcNow.AddDays(14);
    
            var loan = new Loan
            {
                BookId = dto.BookId,
                MemberId = dto.MemberId,
                LoanDate = loanDate,
                DueDate = dueDate,
                ReturnedDate = null
            };
            var saveLoan = await _loanService.CreateLoanAsync(loan);
            _logger.LogInformation("[CreateLoan] Loan created: {LoanId} for BookId={BookId}, MemberId={MemberId}",
                loan.Id, loan.BookId, loan.MemberId);

            return Result<long>.Success(loan.Id);
        }
    }
}
