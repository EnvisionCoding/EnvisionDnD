using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'abilities'.</summary>
[Table("abilities")]
public class Abilities
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("name")]
    // NOT NULL
    public string Name { get; set; }

    [Column("short_name")]
    // NOT NULL
    public string ShortName { get; set; }

}