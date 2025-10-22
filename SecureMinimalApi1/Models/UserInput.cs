using System.ComponentModel.DataAnnotations;

namespace MyApp.Models
{
    // DTO for user input with validation attributes.
    // - [Required]: ensures values are supplied.
    // - [EmailAddress]: checks correct email shape.
    // - [StringLength]: constrains length to mitigate overly long inputs.
    // - [Range]: ensures numeric values are within allowed bounds.
    public class UserInput
    {
        [Required]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
        public string? Name { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string? Email { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
        public string? Password { get; set; }

        [Range(1, 120, ErrorMessage = "Age must be between 1 and 120.")]
        public int Age { get; set; }
    }
}