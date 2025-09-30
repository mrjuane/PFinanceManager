using System;
using System.Collections.Generic;

namespace PFinanceDLL.Models;

public partial class Tax
{
    public int Id { get; set; }

    public decimal PercentVal { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreateDate { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime? ModifiedDate { get; set; }

    public string? ModifyBy { get; set; }
}
