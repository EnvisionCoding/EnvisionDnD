using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'fts_feats_config'.</summary>
[Table("fts_feats_config")]
public class FtsFeatsConfig
{
    [Column("k")]
    [PrimaryKey]
    public string K { get; set; }

    [Column("v")]
    public string V { get; set; }

}