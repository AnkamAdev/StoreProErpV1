namespace StoreProERP.Services.DTOs.Users;

public class UserEditDto
{
    public int UserId { get; set; }

    public string UserName { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string? Email { get; set; }

    public string? Password { get; set; }

    public bool IsActive { get; set; } = true;
}