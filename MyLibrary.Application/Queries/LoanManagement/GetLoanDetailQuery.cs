using MediatR;
using Microsoft.EntityFrameworkCore;
using MyLibrary.Application.Common;
using MyLibrary.Application.DTOs.LoanManagement;
using MyLibrary.Application.Services;
using MyLibrary.Infrastructure.Data;
using static MyLibrary.Application.DTOs.LoanManagement.LoanDetailDTO;

namespace MyLibrary.Application.Queries.LoanManagement
{
    public class GetLoanDetailQuery : IRequest<Result<LoanDetailDTO>>
    {
        public long LoanId { get; set; }
    }

    public class GetLoanDetailQueryHandler : IRequestHandler<GetLoanDetailQuery, Result<LoanDetailDTO>>
    {
        private readonly ILoanService _loanService;
        private readonly ILogger<GetLoanDetailQueryHandler> _logger;

        public GetLoanDetailQueryHandler(ILoanService loanService, ILogger<GetLoanDetailQueryHandler> logger)
        {
            _loanService = loanService;
            _logger = logger;
        }

        public async Task<Result<LoanDetailDTO>> Handle(GetLoanDetailQuery request, CancellationToken cancellationToken)
        {
            var loan = await _loanService.GetByIdAsync(request.LoanId);
            if (loan == null)
                return Result<LoanDetailDTO>.Failure("Loan not found.");

            if (loan.Book == null || loan.Member == null)
                return Result<LoanDetailDTO>.Failure("Loan is missing related book or member.");

            var isReturned = loan.ReturnedDate.HasValue;
            var isOverdue = !isReturned && loan.DueDate < DateTime.UtcNow;

            var dto = new LoanDetailDTO
            {
                LoanId = loan.Id,
                LoanDate = loan.LoanDate,
                DueDate = loan.DueDate,
                ReturnedDate = loan.ReturnedDate,
                IsReturned = isReturned,
                IsOverdue = isOverdue,

                Book = new LoanBookInfoDTO
                {
                    BookId = loan.Book.Id,
                    Isbn = loan.Book.Isbn,
                    Title = loan.Book.Title,
                    Author = loan.Book.Author,
                    Category = loan.Book.Category,
                    TotalCopies = loan.Book.TotalCopies,
                    AvailableCopies = loan.Book.AvailableCopies
                },

                Member = new LoanMemberInfoDTO
                {
                    MemberId = loan.Member.Id,
                    MemberNumber = loan.Member.MemberNumber,
                    FullName = loan.Member.FullName,
                    Email = loan.Member.Email,
                    RegisteredAt = loan.Member.RegisteredAt
                }
            };

            return Result<LoanDetailDTO>.Success(dto);
        }
    }
}