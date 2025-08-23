using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'point_buy_rules'.</summary>
[Table("point_buy_rules")]
public class PointBuyRules
{
    [Column("score")]
    [PrimaryKey, AutoIncrement]
    public long? Score { get; set; }

    [Column("cost")]
    // NOT NULL
    public long Cost { get; set; }

}