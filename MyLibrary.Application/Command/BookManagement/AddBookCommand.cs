using MediatR;
using MyLibrary.Application.Common;
using MyLibrary.Application.DTOs.BookManagement;
using MyLibrary.Application.Services;
using MyLibrary.Infrastructure.Data;
using MyLibrary.Domain.Entities;


namespace MyLibrary.Application.Command.BookManagement
{
    public class AddBookCommand : IRequest<Result<long>>
    {
        public AddBookInputDTO InputDTO { get; set; } = null!;
    }

    public class AddBookCommandHandler : IRequestHandler<AddBookCommand, Result<long>>
    {
        private readonly IBookService _bookService;
        private readonly ILogger<AddBookCommandHandler> _logger;

        public AddBookCommandHandler(
            AppDbContext db,
            IBookService bookService,
            ILogger<AddBookCommandHandler> logger)
        {
            _bookService = bookService;
            _logger = logger;
        }

        public async Task<Result<long>> Handle(AddBookCommand request, CancellationToken cancellationToken)
        {
            var dto = request.InputDTO;

            if (string.IsNullOrWhiteSpace(dto.Isbn))
                return Result<long>.Failure("International standard book number is required.");

            if (string.IsNullOrWhiteSpace(dto.Title))
                return Result<long>.Failure("Title is required.");

            if (dto.TotalCopies <= 0)
                return Result<long>.Failure("TotalCopies must be greater than zero.");

            var existing = await _bookService.IsIsbnExistsAsync(dto.Isbn);
                
            if (existing != false)
                return Result<long>.Failure($"Book with ISBN {dto.Isbn} already exists.");

            var book = new Domain.Entities.Book
            {
                Isbn = dto.Isbn.Trim(),
                Title = dto.Title.Trim(),
                Author = dto.Author.Trim(),
                Category = dto.Category?.Trim() ?? string.Empty,
                TotalCopies = dto.TotalCopies,
                AvailableCopies= dto.TotalCopies
            };

            var saveResult = await _bookService.AddBookAsync(book);

            if (saveResult.IsFailure)
                return Result<long>.Failure(saveResult.Error);

            _logger.LogInformation("[AddBook] Book saved: {Id}", saveResult.Value);

            return Result<long>.Success(saveResult.Value);
        }
    }
}