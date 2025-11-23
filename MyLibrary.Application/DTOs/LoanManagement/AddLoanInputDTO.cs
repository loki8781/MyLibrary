using MyLibrary.Domain.Entities;

namespace MyLibrary.Application.DTOs.LoanManagement
{
    public class AddLoanInputDTO
    {
        public int BookId { get; set; }
        public int MemberId { get; set; }
    }
}
