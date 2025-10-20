using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BaiTapSql.Models;

public partial class Book
{
    public int BookId { get; set; }

    [MaxLength(100)]
    public string Title { get; set; } = null!;

    public string? Author { get; set; }

    public int? CategoryId { get; set; }

    public decimal? Price { get; set; }

    public int? StockQuantity { get; set; }

    public int? PublicationYear { get; set; }

    public virtual Category? Category { get; set; }

    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
}
