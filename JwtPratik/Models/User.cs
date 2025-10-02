namespace JwtPratik.Models;

public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = default!;
    // Not: Gerçekte plain tutma. Aşağıda BCrypt hash'leyip kaydedeceğiz.
    public string PasswordHash { get; set; } = default!;
}
