using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'fts_feats'.</summary>
[Table("fts_feats")]
public class FtsFeats
{
    [Column("name")]
    public string Name { get; set; }

    [Column("description")]
    public string Description { get; set; }

    [Column("feat_level")]
    public string FeatLevel { get; set; }

}