using System;
using System.Collections.Generic;

namespace dataaccess;

public partial class Container
{
    public string Id { get; set; } = null!;

    public string Publicid { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? OwnedBy { get; set; }

    public bool? IsDeleted { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual User? OwnedByNavigation { get; set; }

    public virtual ICollection<Item> Items { get; set; } = new List<Item>();
}
