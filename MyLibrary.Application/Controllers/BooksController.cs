using MediatR;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MyLibrary.Application.Command;
using MyLibrary.Application.Command.Book;
using MyLibrary.Application.Command.BookManagement;
using MyLibrary.Application.DTOs.BookManagement;
using MyLibrary.Application.Queries.BookManagement;
using Swashbuckle.Swagger.Annotations;



namespace MyLibrary.Application.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly ILogger<BooksController> _logger;
        private readonly IMediator _mediator;

        public BooksController(ILogger<BooksController> logger, IMediator mediator)
        {
            _logger = logger;
            _mediator = mediator;
        }
        [HttpPost("")]
        [ProducesResponseType(typeof(long), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [SwaggerOperation(
          OperationId = nameof(AddBook),
          Tags = new[] { "Books - Management" }
      )]
        public async Task<IActionResult> AddBook([FromBody] AddBookInputDTO inputDTO)
        { 
            var command = new AddBookCommand
            {
                InputDTO = inputDTO
            };

            var result = await _mediator.Send(command);

            if (result.IsFailure)
            {
                _logger.LogError($"[AddBook] {result.Error}");
                ModelState.AddModelError("Error", result.Error);
                return ValidationProblem();
            }

            return Ok(new
            {
                BookId = result.Value,
                Message = "Book added successfully."
            });
        }

        [HttpGet("{bookId:long}")]
        [ProducesResponseType(typeof(BookDetailDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [SwaggerOperation(
           OperationId = nameof(GetBookById),
           Tags = new[] { "Books - Query" }
       )]
        public async Task<IActionResult> GetBookById([FromRoute] long bookId)
        {
            var query = new GetBookDetailQuery
            {
                BookId = bookId
            };

            var result = await _mediator.Send(query);

            if (result.IsFailure)
            {
                _logger.LogError("[GetBookById] {Error}", result.Error);
                ModelState.AddModelError("Error", result.Error);
                return ValidationProblem();
            }

            return Ok(result.Value);
        }

        [HttpGet("")]
        [ProducesResponseType(typeof(IEnumerable<BookDetailDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [SwaggerOperation(
             OperationId = nameof(GetBooks),
             Tags = new[] { "Books - Query" }
         )]
        public async Task<IActionResult> GetBooks()
        {
            var query = new GetBookListQuery();     
            var result = await _mediator.Send(query);

            if (result.IsFailure)
            {
                _logger.LogError("[GetBooks] {Error}", result.Error);
                ModelState.AddModelError("Error", result.Error);
                return ValidationProblem();
            }

            return Ok(result.Value);
        }

        [HttpPut("{bookId:long}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [SwaggerOperation(
            OperationId = nameof(UpdateBook),
            Tags = new[] { "Books - Management" }
        )]
        public async Task<IActionResult> UpdateBook([FromRoute] long bookId, [FromBody] UpdateBookInputDTO inputDto)
        {
            var command = new UpdateBookCommand
            {
                BookId = bookId,
                InputDTO = inputDto
            };

            var result = await _mediator.Send(command);

            if (result.IsFailure)
            {
                _logger.LogError("[UpdateBook] {Error}", result.Error);
                ModelState.AddModelError("Error", result.Error);
                return ValidationProblem();
            }

            return Ok(new
            {
                BookId = result.Value,
                Message = "Book edited successfully."
            });
        }

        [HttpDelete("{bookId:long}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [SwaggerOperation(
           OperationId = nameof(DeleteBook),
           Tags = new[] { "Books - Management" }
       )]
        public async Task<IActionResult> DeleteBook([FromRoute] long bookId)
        {
            var command = new DeleteBookCommand
            {
                BookId = bookId
            };

            var result = await _mediator.Send(command);

            if (result.IsFailure)
            {
                _logger.LogError("[DeleteBook] {Error}", result.Error);
                ModelState.AddModelError("Error", result.Error);
                return ValidationProblem();
            }

            return Ok();
        }

    }
}
