using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'shields'.</summary>
/// <remarks>
/// // FK: item_id -> items(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// </remarks>
[Table("shields")]
public class Shields
{
    [Column("item_id")]
    [PrimaryKey, AutoIncrement]
    public long? ItemId { get; set; }

    [Column("ac_bonus")]
    // NOT NULL
    // DEFAULT 2
    public long AcBonus { get; set; }

}