using System.ComponentModel.DataAnnotations;

namespace DigiExam.Application.DTOs.CustomerDto
{
    public class CreateCustomerDto
    {
        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [RegularExpression(@"^[^@\s]+@[a-z0-9.-]+\.[a-z]{2,}$", ErrorMessage = "Domain must be lowercase (example: user@example.com)")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Range(0, 500000)]
        public decimal Balance { get; set; }
    }
}
