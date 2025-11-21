using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MyLibrary.Application.DTOs.Book;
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
        public async Task<IActionResult> AddBook([FromBody] AddBookInputDTO request)
        {
            if (request == null)
            {
                ModelState.AddModelError("Request", "Request body cannot be empty.");
                return ValidationProblem();
            }

            var result = await _mediator.Send(request);

            if (result.IsFailure)
            {
 

                _logger.LogError("[AddBook] {Error}", result.Error);
                ModelState.AddModelError("Error", result.Error);
                return ValidationProblem();
            }

            return Ok(new
            {
                BookId = result.Value,
                Message = "Book added successfully."
            });
        }

    }
}
