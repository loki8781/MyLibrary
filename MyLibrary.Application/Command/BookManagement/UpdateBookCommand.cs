using MediatR;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using MyLibrary.Application.Common;
using MyLibrary.Application.DTOs.BookManagement;
using MyLibrary.Application.Services;
using MyLibrary.Domain.Entities;

namespace MyLibrary.Application.Command.Book
{
    public class UpdateBookCommand : IRequest<Result<long>>
    {
        public long BookId { get; set; }
        public UpdateBookInputDTO InputDTO { get; set; } = null!;
    }

    public class UpdateBookCommandHandler : IRequestHandler<UpdateBookCommand, Result<long>>
    {
  
        private readonly IBookService _bookService;
        private readonly ILogger<UpdateBookCommandHandler> _logger;

        public UpdateBookCommandHandler(
            IBookService bookService,
            ILogger<UpdateBookCommandHandler> logger)
        {
            _bookService = bookService;
            _logger = logger;
        }

        public async Task<Result<long>> Handle(UpdateBookCommand request, CancellationToken cancellationToken)
        {
            var dto = request.InputDTO; 

            if (string.IsNullOrWhiteSpace(dto.Isbn))
                return Result<long>.Failure("ISBN is required.");

            if (string.IsNullOrWhiteSpace(dto.Title))
                return Result<long>.Failure("Title is required.");

            if (dto.TotalCopies <= 0)
                return Result<long>.Failure("TotalCopies must be greater than zero.");

            var book = await _bookService.GetByIdAsync(request.BookId);
            if (book == null)
                return Result<long>.Failure("Book not found.");

            var isbnUsed = await _bookService.IsIsbnExistsAsync(dto.Isbn);
            if (isbnUsed)
                return Result<long>.Failure($"ISBN {dto.Isbn} is already used by another book.");

            book.Isbn = dto.Isbn.Trim();
            book.Title = dto.Title.Trim();
            book.Author = dto.Author.Trim();
            book.Category = dto.Category?.Trim() ?? string.Empty;
            book.TotalCopies = dto.TotalCopies;
            book.AvailableCopies = dto.AvailableCopies;

            var updateResult = await _bookService.UpdateAsync(request.BookId,book);

            if (updateResult.IsFailure)
                return Result<long>.Failure(updateResult.Error);

            _logger.LogInformation("[UpdateBook] Book updated: {Id}", request.BookId);

            return Result<long>.Success(updateResult.Value);
        }
    }
}
