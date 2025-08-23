using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'fts_features_idx'.</summary>
[Table("fts_features_idx")]
public class FtsFeaturesIdx
{
    [Column("segid")]
    [PrimaryKey]
    public string Segid { get; set; }

    [Column("term")]
    [PrimaryKey]
    public string Term { get; set; }

    [Column("pgno")]
    public string Pgno { get; set; }

}