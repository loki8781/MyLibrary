using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MyLibrary.Application.Common;
using MyLibrary.Application.DTOs.BookManagement;
using MyLibrary.Application.Services;
using MyLibrary.Infrastructure.Data;

namespace MyLibrary.Application.Queries.BookManagement
{
    public class GetBookDetailQuery : IRequest<Result<BookDetailDTO>>
    {
        public long BookId { get; set; }
    }

    public class GetBookDetailQueryHandler : IRequestHandler<GetBookDetailQuery, Result<BookDetailDTO>>
    {
        private readonly IBookService _bookService;
        private readonly ILogger<GetBookDetailQueryHandler> _logger;

        public GetBookDetailQueryHandler(IBookService bookService, ILogger<GetBookDetailQueryHandler> logger)
        {
            _bookService = bookService;
            _logger = logger;
        }

        public async Task<Result<BookDetailDTO>> Handle(GetBookDetailQuery request, CancellationToken cancellationToken)
        {
            var book = await _bookService.GetBookDetailAsync(request.BookId);

            if (book == null)
                return Result<BookDetailDTO>.Failure("Book not found.");

            var bookDetail = new BookDetailDTO
            {
                BookId = book.Id,
                Isbn = book.Isbn,
                Title = book.Title,
                Author = book.Author,
                Category = book.Category,
                TotalCopies = book.TotalCopies,
                AvailableCopies = book.AvailableCopies
            };
            return Result<BookDetailDTO>.Success(bookDetail);

        }
    }
}
