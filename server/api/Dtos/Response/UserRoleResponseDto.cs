namespace api.Dtos.Response;

public class UserRoleResponseDto
{
    public Guid PublicId { get; set; }
    public string Name { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}