using MediatR;
using Microsoft.Extensions.Logging;
using MyLibrary.Application.Common;
using MyLibrary.Application.DTOs.MemberManagement;
using MyLibrary.Application.Services;

namespace MyLibrary.Application.Command.MemberManagement
{
    public class UpdateMemberCommand : IRequest<Result<bool>>
    {
        public long MemberId { get; set; }
        public AddMemberInputDTO InputDTO { get; set; } = null!;
    }

    public class UpdateMemberCommandHandler : IRequestHandler<UpdateMemberCommand, Result<bool>>
    {
        private readonly IMemberService _memberService;
        private readonly ILogger<UpdateMemberCommandHandler> _logger;

        public UpdateMemberCommandHandler(
            IMemberService memberService,
            ILogger<UpdateMemberCommandHandler> logger)
        {
            _memberService = memberService;
            _logger = logger;
        }

        public async Task<Result<bool>> Handle(UpdateMemberCommand request, CancellationToken cancellationToken)
        {
            var dto = request.InputDTO;

            var member = await _memberService.GetByIdAsync(request.MemberId);
            if (member == null)
                return Result<bool>.Failure("Member not found.");

            if (!string.IsNullOrWhiteSpace(dto.Email))
            {
                if (!IsValidEmail(dto.Email))
                    return Result<bool>.Failure("Invalid email format.");

                if (await _memberService.IsEmailExistsAsync(dto.Email) && dto.Email.Trim() != member.Email)
                    return Result<bool>.Failure($"Email '{dto.Email}' is already used by another member.");
            }

            member.FullName = dto.FullName?.Trim() ?? member.FullName;
            member.Email = dto.Email?.Trim() ?? member.Email;

            var result = await _memberService.UpdateAsync(request.MemberId, member);

            return result.IsFailure
                ? Result<bool>.Failure(result.Error)
                : Result<bool>.Success(true);
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch { return false; }
        }
    }
}
