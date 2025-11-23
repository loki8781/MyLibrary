using Microsoft.EntityFrameworkCore;
using MyLibrary.Application.Common;
using MyLibrary.Domain.Entities;
using MyLibrary.Infrastructure.Data;

namespace MyLibrary.Application.Services
{
    public interface IMemberService
    {
        Task<Result<long>> AddMemberAsync(Member member);
        Task<List<Member>> GetAllAsync();
        Task<Member?> GetByIdAsync(long id);
        Task<Result<long>> UpdateAsync(long id, Member updated);
        Task<Result> DeleteAsync(long id);
        Task<bool> IsEmailExistsAsync(string email);
        Task<Member?> GetMemberDetailAsync(long memberId);
        Task<List<Member>> GetMemberListAsync();
        Task<bool> IsMemberNumberExistsAsync(string number);
    }

    public class MemberService : IMemberService
    {
        private readonly AppDbContext _dbContext;

        public MemberService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Result<long>> AddMemberAsync(Member member)
        {
            _dbContext.Members.Add(member);
            await _dbContext.SaveChangesAsync();

            return Result<long>.Success(member.Id);
        }

        public async Task<List<Member>> GetAllAsync()
        {
            return await _dbContext.Members.ToListAsync();
        }

        public async Task<Member?> GetByIdAsync(long id)
        {
            return await _dbContext.Members.FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<Result<long>> UpdateAsync(long id, Member updated)
        {
            var member = await _dbContext.Members.FirstOrDefaultAsync(m => m.Id == id);
            member.FullName = updated.FullName;
            member.Email = updated.Email;

            await _dbContext.SaveChangesAsync();
            return Result<long>.Success(member.Id);
        }

        public async Task<Result> DeleteAsync(long id)
        {
            var member = await _dbContext.Members.FirstOrDefaultAsync(m => m.Id == id);
            _dbContext.Members.Remove(member);
            await _dbContext.SaveChangesAsync();

            return Result.Success();
        }

        public async Task<bool> IsEmailExistsAsync(string email)
        {
            return await _dbContext.Members
                .AnyAsync(x => x.Email == email);
        }

        public async Task<Member?> GetMemberDetailAsync(long memberId)
        {
            return await _dbContext.Members
                .FirstOrDefaultAsync(x => x.Id == memberId);
        }

        public async Task<List<Member>> GetMemberListAsync()
        {
            return await _dbContext.Members
                .ToListAsync();
        }

        public async Task<bool> IsMemberNumberExistsAsync(string number)
        {
            return await _dbContext.Members
                 .AnyAsync(x => x.MemberNumber == number);
        }
    }
}
