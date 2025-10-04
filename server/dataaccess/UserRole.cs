using System;
using System.Collections.Generic;

namespace dataaccess;

public partial class UserRole
{
    public long Id { get; set; }

    public string Publicid { get; set; } = null!;

    public string Name { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
