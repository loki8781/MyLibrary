using MediatR;
using Microsoft.EntityFrameworkCore;
using MyLibrary.Application.Common;
using MyLibrary.Application.DTOs.Book;
using MyLibrary.Application.Services;
using MyLibrary.Domain.Entities;
using MyLibrary.Infrastructure.Data;

namespace MyLibrary.Application.Command
{
    public class AddbookCommand : IRequestHandler<AddBookInputDTO, Result<long>>
    {
        private readonly AppDbContext _db;
        private readonly IBookService _bookService;
        private readonly ILogger<AddbookCommand> _logger;

        public AddbookCommand(AppDbContext db,IBookService bookService, ILogger<AddbookCommand> logger)
        {
            _db = db;
            _bookService = bookService;
            _logger = logger;
        }

        public async Task<Result<long>> Handle(AddBookInputDTO request, CancellationToken cancellationToken)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(request.Isbn))
                    return Result<long>.Failure("International standard book number is required.");

                if (string.IsNullOrWhiteSpace(request.Title))
                    return Result<long>.Failure("Title is required.");

                if (request.TotalCopies <= 0)
                    return Result<long>.Failure("TotalCopies must be greater than zero.");

                // Duplicate check
                var existing = await _db.Books.FirstOrDefaultAsync(x => x.Isbn == request.Isbn);
                if (existing != null)
                {
                    return Result<long>.Failure(
                        $"Book with ISBN {request.Isbn} already exists (Id={existing.Id}).");
                }

                var book = new Book
                {
                    Title = request.Title.Trim(),
                    Author = request.Author.Trim()
                };

                var result = await _bookService.AddBookAsync(book);

                _logger.LogInformation("[AddBook] Book saved: {Id}", book.Id);

                return Result<long>.Success(result.Value);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[AddBook] Unexpected error");
                return Result<long>.Failure("Unexpected error occurred.");
            }
        }
    }
}
