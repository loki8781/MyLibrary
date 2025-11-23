using MediatR;
using MyLibrary.Application.Common;

namespace MyLibrary.Application.DTOs.BookManagement
{
    public class AddBookInputDTO : IRequest<Result<long>>
    {
        public string Isbn { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string? Category { get; set; }
        public int TotalCopies { get; set; }
    }
}
