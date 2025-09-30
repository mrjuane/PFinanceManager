using System;
using System.Collections.Generic;

namespace PFinanceDLL.Models;

public partial class Invoice
{
    public int Id { get; set; }

    public string Place { get; set; } = null!;

    public string InvoiceNumber { get; set; } = null!;

    public DateTime InvoiceDate { get; set; }

    public string? Description { get; set; }

    public decimal SubTotal { get; set; }

    public decimal Tax { get; set; }

    public decimal TaxValue { get; set; }

    public decimal Total { get; set; }

    public int AccountId { get; set; }

    public string? FileImgPath { get; set; }

    public DateTime CreateDate { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime? ModifiedDate { get; set; }

    public string? ModifyBy { get; set; }

    public virtual Account Account { get; set; } = null!;
}
