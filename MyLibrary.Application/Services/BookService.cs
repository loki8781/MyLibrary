using Microsoft.EntityFrameworkCore;
using MyLibrary.Application.Common;
using MyLibrary.Application.DTOs.BookManagement;
using MyLibrary.Domain.Entities;
using MyLibrary.Infrastructure.Data;
using System.Net;

namespace MyLibrary.Application.Services
{
    public interface IBookService
    {
        Task<Result<long>> AddBookAsync(Book book);
        Task<List<Book>> GetAllAsync();
        Task<Book?> GetByIdAsync(long id);
        Task<Result<long>> UpdateAsync(long id, Book updated);
        Task<Result> DeleteAsync(long id);
        Task<bool> IsIsbnExistsAsync(string isbn);
        Task<Book?> GetBookDetailAsync(long bookId);
        Task<List<Book>> GetBookListAsync();
    }

    public class BookService : IBookService
    {
        private readonly AppDbContext _dbContext;

        public BookService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Result<long>> AddBookAsync(Book book)
        {

            _dbContext.Books.Add(book);
            await _dbContext.SaveChangesAsync();

            return Result<long>.Success(book.Id);
        }

        public async Task<List<Book>> GetAllAsync()
        {
            return await _dbContext.Books.ToListAsync();
        }

        public async Task<Book?> GetByIdAsync(long id)
        {
            return await _dbContext.Books.FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<Result<long>> UpdateAsync(long id, Book updated)
        {
            var book = await _dbContext.Books.FirstOrDefaultAsync(b => b.Id == id);

            book.Title = updated.Title;
            book.Author = updated.Author;
            book.TotalCopies = updated.TotalCopies;
            book.Title = updated.Title;
            book.Category = updated.Category;
            book.AvailableCopies = updated.AvailableCopies;
            book.Isbn = updated.Isbn;
            book.Loans = updated.Loans;

            await _dbContext.SaveChangesAsync();
            return Result<long>.Success(book.Id);
        }

        public async Task<Result> DeleteAsync(long id)
        {
            var book = await _dbContext.Books.FirstOrDefaultAsync(b => b.Id == id);

            _dbContext.Books.Remove(book);
            await _dbContext.SaveChangesAsync();
            return Result.Success();
        }

        public async Task<bool> IsIsbnExistsAsync(string isbn)
        {
            return await _dbContext.Books
                .AsNoTracking()
                .AnyAsync(x => x.Isbn == isbn);
        }

        public async Task<Book?> GetBookDetailAsync(long bookId)
        {
            return await _dbContext.Books
                .FirstOrDefaultAsync(x => x.Id == bookId);
        }

        public async Task<List<Book>> GetBookListAsync()
        {
            return await _dbContext.Books
            .ToListAsync();
        }

       
    }
}