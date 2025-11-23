using MediatR;
using Microsoft.AspNetCore.Mvc;
using MyLibrary.Application.Command;
using MyLibrary.Application.Command.MemberManagement;
using MyLibrary.Application.DTOs.MemberManagement;
using MyLibrary.Application.Queries.MemberManagement;



namespace MyLibrary.Application.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MembersController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<MembersController> _logger;

        public MembersController(IMediator mediator, ILogger<MembersController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpPost("")]
        public async Task<IActionResult> AddMember([FromBody] AddMemberInputDTO inputDTO)
        {
            var command = new AddMemberCommand
            {
                InputDTO = inputDTO
            };

            var result = await _mediator.Send(command);

            if (result.IsFailure)
            {
                _logger.LogError($"[AddMember] {result.Error}");
                ModelState.AddModelError("Error", result.Error);
                return ValidationProblem();
            }

            return Ok(new
            {
                MemberId = result.Value,
                Message = "Member added successfully."
            });
        }

        [HttpGet("{memberId:long}")]
        public async Task<IActionResult> GetMemberById(long memberId)
        {
            var query = new GetMemberDetailQuery
            {
                MemberId = memberId
            };

            var result = await _mediator.Send(query);

            if (result.IsFailure)
            {
                _logger.LogError($"[GetMemberById] {result.Error}");
                ModelState.AddModelError("Error", result.Error);
                return ValidationProblem();
            }

            return Ok(result.Value);
        }

        [HttpGet("")]
        public async Task<IActionResult> GetMembers()
        {
            var query = new GetMemberListQuery();

            var result = await _mediator.Send(query);

            if (result.IsFailure)
            {
                _logger.LogError($"[GetMembers] {result.Error}");
                ModelState.AddModelError("Error", result.Error);
                return ValidationProblem();
            }

            return Ok(result.Value);
        }

        [HttpPut("{memberId:long}")]
        public async Task<IActionResult> UpdateMember(long memberId, [FromBody] AddMemberInputDTO inputDTO)
        {
            var command = new UpdateMemberCommand
            {
                MemberId = memberId,
                InputDTO = inputDTO
            };

            var result = await _mediator.Send(command);

            if (result.IsFailure)
            {
                _logger.LogError($"[UpdateMember] {result.Error}");
                ModelState.AddModelError("Error", result.Error);
                return ValidationProblem();
            }

            return Ok(new
            {
                MemberId = memberId,
                Message = "Member updated successfully."
            });
        }

        [HttpDelete("{memberId:long}")]
        public async Task<IActionResult> DeleteMember(long memberId)
        {
            var command = new DeleteMemberCommand
            {
                MemberId = memberId
            };

            var result = await _mediator.Send(command);

            if (result.IsFailure)
            {
                _logger.LogError($"[DeleteMember] {result.Error}");
                ModelState.AddModelError("Error", result.Error);
                return ValidationProblem();
            }

            return Ok(new
            {
                MemberId = memberId,
                Message = "Member deleted successfully."
            });
        }
    }
}
