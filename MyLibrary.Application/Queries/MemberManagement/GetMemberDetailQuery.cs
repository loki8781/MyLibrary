using MediatR;
using Microsoft.Extensions.Logging;
using MyLibrary.Application.Common;
using MyLibrary.Application.DTOs.MemberManagement;
using MyLibrary.Application.Services;

namespace MyLibrary.Application.Queries.MemberManagement
{
    public class GetMemberDetailQuery : IRequest<Result<MemberDetailDTO>>
    {
        public long MemberId { get; set; }
    }

    public class GetMemberDetailQueryHandler : IRequestHandler<GetMemberDetailQuery, Result<MemberDetailDTO>>
    {
        private readonly IMemberService _memberService;
        private readonly ILogger<GetMemberDetailQueryHandler> _logger;

        public GetMemberDetailQueryHandler(
            IMemberService memberService,
            ILogger<GetMemberDetailQueryHandler> logger)
        {
            _memberService = memberService;
            _logger = logger;
        }

        public async Task<Result<MemberDetailDTO>> Handle(GetMemberDetailQuery request, CancellationToken cancellationToken)
        {
            var member = await _memberService.GetMemberDetailAsync(request.MemberId);

            if (member == null)
                return Result<MemberDetailDTO>.Failure("Member not found.");

            var dto = new MemberDetailDTO
            {
                MemberId = member.Id,
                MemberNumber = member.MemberNumber,
                FullName = member.FullName,
                Email = member.Email,
                RegisteredAt = member.RegisteredAt
            };

            return Result<MemberDetailDTO>.Success(dto);
        }
    }
}
