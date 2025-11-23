using Microsoft.EntityFrameworkCore;
using MyLibrary.Application.Common;
using MyLibrary.Domain.Entities;
using MyLibrary.Infrastructure.Data;

namespace MyLibrary.Application.Services
{
    public interface ILoanService
    {
        Task<Result<long>> CreateLoanAsync(Loan loan);
        Task<Loan?> GetByIdAsync(long loanId);
        Task<List<Loan>> GetAllAsync();
        Task<Result<long>> ReturnLoanAsync(long loanId);
        Task<Result> DeleteLoanAsync(long loanId);
    }

    public class LoanService : ILoanService
    {
        private readonly AppDbContext _context;

        public LoanService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Result<long>> CreateLoanAsync(Loan loan)
        {
            _context.Loans.Add(loan);
            var book = await _context.Books.FirstOrDefaultAsync(x => x.Id == loan.BookId);
            book.AvailableCopies -= 1;
            await _context.SaveChangesAsync();
            return Result<long>.Success(loan.Id);
        }


        public async Task<Loan?> GetByIdAsync(long loanId)
        {
            return await _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .FirstOrDefaultAsync(l => l.Id == loanId);
        }

        public async Task<List<Loan>> GetAllAsync()
        {
            return await _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .ToListAsync();
        }

      
        public async Task<Result<long>> ReturnLoanAsync(long loanId)
        {
            var loan = await _context.Loans
                .Include(l => l.Book)
                .FirstOrDefaultAsync(l => l.Id == loanId);
            loan.ReturnedDate = DateTime.UtcNow;
            if (loan.Book != null)
                loan.Book.AvailableCopies += 1;
            await _context.SaveChangesAsync();
            return Result<long>.Success(loan.Id);
        }

        public async Task<Result> DeleteLoanAsync(long loanId)
        {
            var loan = await _context.Loans.FirstOrDefaultAsync(l => l.Id == loanId);

            if (loan == null)
                return Result.Failure("Loan not found.");

            _context.Loans.Remove(loan);
            await _context.SaveChangesAsync();

            return Result.Success();
        }
    }
}
