namespace Confraternize.Api.Dtos;

public class RegisterUserDto
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime? BirthDate { get; set; }
    public string Password { get; set; } = string.Empty;
}