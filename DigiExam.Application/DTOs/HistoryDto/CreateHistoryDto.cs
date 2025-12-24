using System.ComponentModel.DataAnnotations;

namespace DigiExam.Application.DTOs.HistoryDto
{
    public class CreateHistoryDto
    {
        [Required]
        public int SenderCustomerId { get; set; }

        [Required]
        public string OperationType { get; set; } = string.Empty;

        [Required]
        [Range(0,100000)]
        public decimal Amount { get; set; }
    }
}
