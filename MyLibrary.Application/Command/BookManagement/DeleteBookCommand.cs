using MediatR;
using Microsoft.Extensions.Logging;
using MyLibrary.Application.Common;
using MyLibrary.Application.Services;
using MyLibrary.Domain.Entities;

namespace MyLibrary.Application.Command.BookManagement
{
    public class DeleteBookCommand : IRequest<Result<bool>>
    {
        public long BookId { get; set; }
    }

    public class DeleteBookCommandHandler : IRequestHandler<DeleteBookCommand, Result<bool>>
    {
        private readonly IBookService _bookService;
        private readonly ILogger<DeleteBookCommandHandler> _logger;

        public DeleteBookCommandHandler(
            IBookService bookService,
            ILogger<DeleteBookCommandHandler> logger)
        {
            _bookService = bookService;
            _logger = logger;
        }

        public async Task<Result<bool>> Handle(DeleteBookCommand request, CancellationToken cancellationToken)
        {
            var book = await _bookService.GetByIdAsync(request.BookId);

            if (book == null)
                return Result<bool>.Failure("Book not found.");

            var deleteResult = await _bookService.DeleteAsync(request.BookId);

            if (deleteResult.IsFailure)
                return Result<bool>.Failure(deleteResult.Error);

            _logger.LogInformation("[DeleteBook] Book deleted: {Id}", request.BookId);

            return Result<bool>.Success(true);
        }
    }
}
