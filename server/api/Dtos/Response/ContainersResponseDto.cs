namespace api.Dtos.Response;

public class ContainersResponseDto
{
    public Guid PublicId { get; set; }
    public string Name { get; set; } = null!;
    public UserReducedResponseDto OwnedBy { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}