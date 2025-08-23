using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'fts_feats_idx'.</summary>
[Table("fts_feats_idx")]
public class FtsFeatsIdx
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