using System;
using System.Collections.Generic;

namespace dataaccess;

public partial class Item
{
    public string Id { get; set; } = null!;

    public string Publicid { get; set; } = null!;

    public string Name { get; set; } = null!;

    public decimal Quantity { get; set; }

    public long? UnitOfMeasurementId { get; set; }

    public bool? IsDeleted { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateOnly? DateIn { get; set; }

    public DateOnly? Expiration { get; set; }

    public string? OwnedBy { get; set; }

    public virtual User? OwnedByNavigation { get; set; }

    public virtual UnitOfMeasurement? UnitOfMeasurement { get; set; }

    public virtual ICollection<Container> Containers { get; set; } = new List<Container>();
}
