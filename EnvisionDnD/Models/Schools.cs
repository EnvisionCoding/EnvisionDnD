using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'schools'.</summary>
[Table("schools")]
public class Schools
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("name")]
    // NOT NULL
    public string Name { get; set; }

}