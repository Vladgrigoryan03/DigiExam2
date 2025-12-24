namespace DigiExam.Application.DTOs.HistoryDto
{
    public class ResponceHistoryDto
    {
        public int Id { get; set; }
        public int SenderCustomerId { get; set; }
        public string OperationType { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
