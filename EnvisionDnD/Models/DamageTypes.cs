using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'damage_types'.</summary>
[Table("damage_types")]
public class DamageTypes
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("name")]
    // NOT NULL
    public string Name { get; set; }

}