using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'features'.</summary>
[Table("features")]
public class Features
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("name")]
    // NOT NULL
    public string Name { get; set; }

    [Column("description")]
    // NOT NULL
    public string Description { get; set; }

}