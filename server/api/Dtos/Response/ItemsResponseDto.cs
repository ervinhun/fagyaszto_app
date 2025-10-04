namespace api.Dtos.Response;

public class ItemsResponseDto
{
    public Guid PublicId { get; set; }
    public string Name { get; set; } = null!;
    public decimal Quantity { get; set; }
    public UoMRepsonseDto? UnitOfMeasurement { get; set; }
    public UserReducedResponseDto OwnedBy { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DateIn { get; set; }
    public DateTime? Expiration { get; set; }

    // Optional: containers holding this item
    public List<ContainersResponseDto>? Containers { get; set; }
}