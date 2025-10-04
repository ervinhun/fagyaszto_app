using System;
using System.Collections.Generic;

namespace dataaccess;

public partial class User
{
    public string Id { get; set; } = null!;

    public string Publicid { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Username { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public long? RoleId { get; set; }

    public bool? IsDeleted { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? LastLogin { get; set; }

    public string? Token { get; set; }

    public DateTime? TokenExpiration { get; set; }

    public DateTime? TokenCreatedAt { get; set; }

    public DateTime? TokenUsedAt { get; set; }

    public string? IpAddress { get; set; }

    public bool? TokenRevoked { get; set; }

    public virtual ICollection<Container> Containers { get; set; } = new List<Container>();

    public virtual ICollection<Item> Items { get; set; } = new List<Item>();

    public virtual UserRole? Role { get; set; }

    public virtual ICollection<UnitOfMeasurement> UnitOfMeasurements { get; set; } = new List<UnitOfMeasurement>();
}
