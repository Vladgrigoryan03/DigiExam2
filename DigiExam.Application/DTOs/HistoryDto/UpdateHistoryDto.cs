using System.ComponentModel.DataAnnotations;

namespace DigiExam.Application.DTOs.HistoryDto
{
    public class UpdateHistoryDto
    {
        [Required]
        public int Id { get; set; }
        public int? SenderCustomerId { get; set; }
        public string? OperationType { get; set; }
        public decimal? Amount { get; set; }
        
    }
}
