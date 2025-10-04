using System;
using System.Collections.Generic;

namespace dataaccess;

public partial class UnitOfMeasurement
{
    public long Id { get; set; }

    public string Publicid { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Abbreviation { get; set; } = null!;

    public string? OwnedBy { get; set; }

    public bool? IsDeleted { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<Item> Items { get; set; } = new List<Item>();

    public virtual User? OwnedByNavigation { get; set; }
}
