namespace api.Dtos.Response;

public class UserRepsonseDto
{
    public Guid Publicid { get; set; }
    public string Name { get; set; } = null!;
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    public UserRoleResponseDto? Role { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLogin { get; set; }
}