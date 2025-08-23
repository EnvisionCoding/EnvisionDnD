using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'backgrounds'.</summary>
[Table("backgrounds")]
public class Backgrounds
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("name")]
    // NOT NULL
    public string Name { get; set; }

    [Column("description")]
    public string Description { get; set; }

}