using MediatR;
using Microsoft.Extensions.Logging;
using MyLibrary.Application.Common;
using MyLibrary.Application.Services;

namespace MyLibrary.Application.Command.MemberManagement
{
    public class DeleteMemberCommand : IRequest<Result<bool>>
    {
        public long MemberId { get; set; }
    }

    public class DeleteMemberCommandHandler : IRequestHandler<DeleteMemberCommand, Result<bool>>
    {
        private readonly IMemberService _memberService;
        private readonly ILogger<DeleteMemberCommandHandler> _logger;

        public DeleteMemberCommandHandler(
            IMemberService memberService,
            ILogger<DeleteMemberCommandHandler> logger)
        {
            _memberService = memberService;
            _logger = logger;
        }

        public async Task<Result<bool>> Handle(DeleteMemberCommand request, CancellationToken cancellationToken)
        {
            var member = await _memberService.GetByIdAsync(request.MemberId);

            if (member == null)
                return Result<bool>.Failure("Member not found.");

            var deleteResult = await _memberService.DeleteAsync(request.MemberId);

            if (deleteResult.IsFailure)
                return Result<bool>.Failure(deleteResult.Error);

            _logger.LogInformation("[DeleteBook] Book deleted: {Id}", request.MemberId);
            return Result<bool>.Success(true);
        }
    }
}
