using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'subclasses'.</summary>
/// <remarks>
/// // FK: class_id -> classes(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// </remarks>
[Table("subclasses")]
public class Subclasses
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("class_id")]
    // NOT NULL
    public long ClassId { get; set; }

    [Column("name")]
    // NOT NULL
    public string Name { get; set; }

    [Column("level_available")]
    // NOT NULL
    // DEFAULT 3
    public long LevelAvailable { get; set; }

}