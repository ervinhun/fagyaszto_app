namespace api.Dtos.Response;

public class UserReducedResponseDto
{
    public Guid Publicid { get; set; }
    public string Name { get; set; } = null!;
    public bool IsDeleted { get; set; }
}