using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'sizes'.</summary>
[Table("sizes")]
public class Sizes
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("name")]
    // NOT NULL
    public string Name { get; set; }

}