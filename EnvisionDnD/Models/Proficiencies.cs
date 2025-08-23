using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'proficiencies'.</summary>
[Table("proficiencies")]
public class Proficiencies
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("kind")]
    // NOT NULL
    public string Kind { get; set; }

    [Column("name")]
    // NOT NULL
    public string Name { get; set; }

}