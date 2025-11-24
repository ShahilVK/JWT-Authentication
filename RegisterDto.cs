using System.ComponentModel.DataAnnotations;

public class RegisterDto
{
    [Required, MinLength(3)]
    public string Username { get; set; }

    [Required, MinLength(6)]
    public string Password { get; set; }

    [Required]
    [RegularExpression("Admin|User", ErrorMessage = "Role must be 'Admin' or 'User'")]
    public string Role { get; set; }
}
