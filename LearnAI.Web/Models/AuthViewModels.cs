using System.ComponentModel.DataAnnotations;

namespace LearnAI.Web.Models
{
    public class RegisterViewModel
    {
        [Required, MaxLength(100)]
        public string? FirstName { get; set; }

        [Required, MaxLength(100)]
        public string? LastName { get; set; }

        [Required, EmailAddress, MaxLength(256)]
        public string? Email { get; set; }

        [Required, Phone, MaxLength(20)]
        public string? Phone { get; set; }

        [Required, MinLength(6), DataType(DataType.Password)]
        public string? Password { get; set; }

        [Required, Compare(nameof(Password), ErrorMessage = "Passwords do not match."), DataType(DataType.Password)]
        public string? ConfirmPassword { get; set; }
    }

    public class LoginViewModel
    {
        [Required, EmailAddress]
        public string? Email { get; set; }

        [Required, DataType(DataType.Password)]
        public string? Password { get; set; }
    }

    public class UserSessionDto
    {
        public Guid Uid { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
    }
}
