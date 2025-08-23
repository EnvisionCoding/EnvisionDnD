using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'items'.</summary>
[Table("items")]
public class Items
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("name")]
    // NOT NULL
    public string Name { get; set; }

    [Column("kind")]
    // NOT NULL
    public string Kind { get; set; }

    [Column("weight")]
    public double? Weight { get; set; }

    [Column("cost_cp")]
    public long? CostCp { get; set; }

    [Column("description")]
    public string Description { get; set; }

}