using System.ComponentModel.DataAnnotations;

namespace DigiExam.Application.DTOs.CustomerDto
{
    public class UpdateCustomerDto
    {
        [Required]
        public int Id { get; set; }
        public string? FirstName;
        public string? LastName { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email format")]
        [RegularExpression(@"^[^@\s]+@[a-z0-9.-]+\.[a-z]{2,}$", ErrorMessage = "Domain must be lowercase (example: user@example.com)")]
        public string? Email { get; set; }

    }
}
