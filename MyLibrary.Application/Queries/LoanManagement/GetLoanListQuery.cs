using MediatR;
using MyLibrary.Application.Common;
using MyLibrary.Application.DTOs.LoanManagement;
using MyLibrary.Application.Queries.LoanManagement;
using MyLibrary.Application.Services;
using MyLibrary.Domain.Entities;
using MyLibrary.Infrastructure.Data;

namespace MyLibrary.Application.Queries.LoanManagement
{
    public class GetLoanListQuery : IRequest<Result<List<LoanDetailDTO>>>
    {
    }

public class GetLoanListQueryHandler : IRequestHandler<GetLoanListQuery, Result<List<LoanDetailDTO>>>
{
        private readonly ILoanService _loanService;
    private readonly ILogger<GetLoanListQueryHandler> _logger;

    public GetLoanListQueryHandler(ILoanService loanService, ILogger<GetLoanListQueryHandler> logger)
    {
        _loanService = loanService;
        _logger = logger;
    }

    public async Task<Result<List<LoanDetailDTO>>> Handle(GetLoanListQuery request, CancellationToken cancellationToken)
    {
            var loans = await _loanService.GetAllAsync();

            if (loans.Count == 0)
                return Result<List<LoanDetailDTO>>.Failure("No loans found.");
        var now = DateTime.UtcNow;

        var dtoList = loans.Select(l =>
        {
            var isReturned = l.ReturnedDate.HasValue;
            var isOverdue = !isReturned && l.DueDate < now;

            return new LoanDetailDTO
            {
                LoanId = l.Id,
                LoanDate = l.LoanDate,
                DueDate = l.DueDate,
                ReturnedDate = l.ReturnedDate,
                IsReturned = isReturned,
                IsOverdue = isOverdue,

                Book = new LoanBookInfoDTO
                {
                    BookId = l.Book.Id,
                    Isbn = l.Book.Isbn,
                    Title = l.Book.Title,
                    Author = l.Book.Author,
                    Category = l.Book.Category,
                    TotalCopies = l.Book.TotalCopies,
                    AvailableCopies = l.Book.AvailableCopies
                },

                Member = new LoanMemberInfoDTO
                {
                    MemberId = l.Member.Id,
                    MemberNumber = l.Member.MemberNumber,
                    FullName = l.Member.FullName,
                    Email = l.Member.Email,
                    RegisteredAt = l.Member.RegisteredAt
                }
            };
        }).ToList();

        return Result<List<LoanDetailDTO>>.Success(dtoList);
    }
}
}