using MediatR;
using Microsoft.Extensions.Logging;
using MyLibrary.Application.Common;
using MyLibrary.Application.DTOs.MemberManagement;
using MyLibrary.Application.Services;

namespace MyLibrary.Application.Queries.MemberManagement
{
    public class GetMemberListQuery : IRequest<Result<List<MemberDetailDTO>>>
    {
    }

    public class GetMemberListQueryHandler : IRequestHandler<GetMemberListQuery, Result<List<MemberDetailDTO>>>
    {
        private readonly IMemberService _memberService;
        private readonly ILogger<GetMemberListQueryHandler> _logger;

        public GetMemberListQueryHandler(
            IMemberService memberService,
            ILogger<GetMemberListQueryHandler> logger)
        {
            _memberService = memberService;
            _logger = logger;
        }

        public async Task<Result<List<MemberDetailDTO>>> Handle(GetMemberListQuery request, CancellationToken cancellationToken)
        {
            var list = await _memberService.GetMemberListAsync();

            if (list == null || list.Count == 0)
                return Result<List<MemberDetailDTO>>.Failure("No members found.");

            var dtoList = list.Select(x => new MemberDetailDTO
            {
                MemberId = x.Id,
                MemberNumber = x.MemberNumber,
                FullName = x.FullName,
                Email = x.Email,
                RegisteredAt = x.RegisteredAt
            }).ToList();

            return Result<List<MemberDetailDTO>>.Success(dtoList);
        }
    }
}
