using System.ComponentModel.DataAnnotations;

public class RegisterModel
{
    [Required] public string Username { get; set; } = null!;
    [Required] public string Email { get; set; } = null!;
    [Required] public string Password { get; set; } = null!;
}