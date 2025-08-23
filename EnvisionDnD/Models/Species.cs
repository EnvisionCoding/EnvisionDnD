using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'species'.</summary>
/// <remarks>
/// // FK: size_id -> sizes(id) ON UPDATE NO ACTION ON DELETE NO ACTION MATCH NONE
/// </remarks>
[Table("species")]
public class Species
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("name")]
    // NOT NULL
    public string Name { get; set; }

    [Column("size_id")]
    // NOT NULL
    public long SizeId { get; set; }

    [Column("speed")]
    // NOT NULL
    // DEFAULT 30
    public long Speed { get; set; }

    [Column("notes")]
    public string Notes { get; set; }

}