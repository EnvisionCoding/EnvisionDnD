using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'feats'.</summary>
[Table("feats")]
public class Feats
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

    [Column("feat_level")]
    // NOT NULL
    // DEFAULT 1
    public long FeatLevel { get; set; }

}