namespace api.Dtos.Response;

public class UoMRepsonseDto
{
    public Guid PublicId { get; set; }
    public string Name { get; set; } = null!;
    public string Abbreviation { get; set; } = null!;
    public UserReducedResponseDto OwnedBy { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}