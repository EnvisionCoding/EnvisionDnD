using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'standard_array_values'.</summary>
[Table("standard_array_values")]
public class StandardArrayValues
{
    [Column("array_name")]
    [PrimaryKey]
    public string ArrayName { get; set; }

    [Column("idx")]
    [PrimaryKey]
    public long Idx { get; set; }

    [Column("value")]
    // NOT NULL
    public long Value { get; set; }

}