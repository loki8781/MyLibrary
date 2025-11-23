using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MyLibrary.Application.Common;
using MyLibrary.Application.DTOs.MemberManagement;
using MyLibrary.Application.Services;
using MyLibrary.Domain.Entities;
using MyLibrary.Infrastructure.Data;


namespace MyLibrary.Application.Command.MemberManagement
{
    public class AddMemberCommand : IRequest<Result<long>>
    {
        public AddMemberInputDTO InputDTO { get; set; } = null!;
    }

    public class AddMemberCommandHandler : IRequestHandler<AddMemberCommand, Result<long>>
    {
        private readonly AppDbContext _appDbContext;
        private readonly IMemberService _memberService;
        private readonly ILogger<AddMemberCommandHandler> _logger;

        public AddMemberCommandHandler( AppDbContext appDbContext,
            IMemberService memberService,
            ILogger<AddMemberCommandHandler> logger)
        {
            _appDbContext = appDbContext;
            _memberService = memberService;
            _logger = logger;
        }

        public async Task<Result<long>> Handle(AddMemberCommand request, CancellationToken cancellationToken)
        {
            var dto = request.InputDTO;

            if (string.IsNullOrWhiteSpace(dto.FullName))
                return Result<long>.Failure("Full name is required.");

            if (string.IsNullOrWhiteSpace(dto.Email))
                return Result<long>.Failure("Email is required.");

            dto.FullName = dto.FullName.Trim();
            dto.Email = dto.Email.Trim();

            if (!IsValidEmail(dto.Email))
                return Result<long>.Failure("Email format is invalid.");
            if (await _memberService.IsEmailExistsAsync(dto.Email))
                return Result<long>.Failure($"Email '{dto.Email}' already exists.");

            var memberNumber = await GenerateMemberNumberAsync();

            var member = new Member
            {
                MemberNumber = memberNumber,
                FullName = dto.FullName,
                Email = dto.Email,
                RegisteredAt = DateTime.UtcNow
            };

            var saveResult = await _memberService.AddMemberAsync(member);

            if (saveResult.IsFailure)
                return Result<long>.Failure(saveResult.Error);

            _logger.LogInformation("[AddMember] Member created: {Id}, MemberNumber={MemberNumber}",
                saveResult.Value, memberNumber);

            return Result<long>.Success(saveResult.Value);
        }
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
        public async Task<string> GenerateMemberNumberAsync()
        {
            var year = DateTime.UtcNow.Year;

            var lastThisYear = await _appDbContext.Members
                .Where(x => x.MemberNumber.StartsWith($"MEM-{year}"))
                .OrderByDescending(x => x.MemberNumber)
                .FirstOrDefaultAsync();

            int nextRunningNumber = 1;

            if (lastThisYear != null)
            {
                string[] parts = lastThisYear.MemberNumber.Split('-');
                if (parts.Length == 3 && int.TryParse(parts[2], out int lastRunning))
                {
                    nextRunningNumber = lastRunning + 1;
                }
            }

            return $"MEM-{year}-{nextRunningNumber.ToString("D4")}";
        }
    }
}
