using MediatR;
using Microsoft.Extensions.Logging;
using MyLibrary.Application.Common;
using MyLibrary.Application.DTOs.BookManagement;
using MyLibrary.Application.Services;

namespace MyLibrary.Application.Queries.BookManagement
{
    public class GetBookListQuery : IRequest<Result<List<BookDetailDTO>>>
    {
    }

    public class GetBookListQueryHandler : IRequestHandler<GetBookListQuery, Result<List<BookDetailDTO>>>
    {
        private readonly IBookService _bookService;
        private readonly ILogger<GetBookListQueryHandler> _logger;

        public GetBookListQueryHandler(
            IBookService bookService,
            ILogger<GetBookListQueryHandler> logger)
        {
            _bookService = bookService;
            _logger = logger;
        }

        public async Task<Result<List<BookDetailDTO>>> Handle(GetBookListQuery request, CancellationToken cancellationToken)
        {
            var list = await _bookService.GetBookListAsync();

            if (list == null || list.Count == 0)
                return Result<List<BookDetailDTO>>.Failure("No books found.");

            var bookList = list.Select(x => new BookDetailDTO
            {
                BookId = x.Id,
                Isbn = x.Isbn,
                Title = x.Title,
                Author = x.Author,
                Category = x.Category,
                TotalCopies = x.TotalCopies,
                AvailableCopies = x.AvailableCopies
            }).ToList();

            return Result<List<BookDetailDTO>>.Success(bookList);
        }
    }
}
