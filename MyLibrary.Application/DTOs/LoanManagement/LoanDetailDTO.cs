namespace MyLibrary.Application.DTOs.LoanManagement
{
    public class LoanDetailDTO
    {
        public long LoanId { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnedDate { get; set; }
        public bool IsReturned { get; set; }
        public bool IsOverdue { get; set; }

        public LoanBookInfoDTO Book { get; set; } = null!;

        public LoanMemberInfoDTO Member { get; set; } = null!;
    }
}
        public class LoanBookInfoDTO
        {
            public long BookId { get; set; }
            public string Isbn { get; set; } = string.Empty;
            public string Title { get; set; } = string.Empty;
            public string Author { get; set; } = string.Empty;
            public string Category { get; set; } = string.Empty;
            public int TotalCopies { get; set; }
            public int AvailableCopies { get; set; }
        }

        public class LoanMemberInfoDTO
        {
            public long MemberId { get; set; }
            public string MemberNumber { get; set; } = string.Empty;
            public string FullName { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public DateTime RegisteredAt { get; set; }
        }


