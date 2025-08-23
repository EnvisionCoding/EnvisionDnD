using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'choice_packs'.</summary>
[Table("choice_packs")]
public class ChoicePacks
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("source_type")]
    // NOT NULL
    public string SourceType { get; set; }

    [Column("source_id")]
    // NOT NULL
    public long SourceId { get; set; }

    [Column("name")]
    // NOT NULL
    public string Name { get; set; }

    [Column("kind")]
    // NOT NULL
    public string Kind { get; set; }

    [Column("picks")]
    // NOT NULL
    public long Picks { get; set; }

    [Column("notes")]
    public string Notes { get; set; }

}