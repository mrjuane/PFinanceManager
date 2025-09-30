using System;
using System.Collections.Generic;

namespace PFinanceDLL.Models;

public partial class Bentity
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? ContactPhone { get; set; }

    public string? ContactEmail { get; set; }

    public string? WebSite { get; set; }

    public string? Description { get; set; }

    public DateTime CreateDate { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime? ModifiedDate { get; set; }

    public string? ModifyBy { get; set; }

    public virtual ICollection<Account> Accounts { get; set; } = new List<Account>();
}
