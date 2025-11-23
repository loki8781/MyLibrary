namespace MyLibrary.Application.DTOs.MemberManagement
{
    public class MemberDetailDTO
    {
        public string MemberNumber { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public DateTime RegisteredAt { get; set; }
        public int MemberId { get; set; }
    }
}
