using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'fts_features_config'.</summary>
[Table("fts_features_config")]
public class FtsFeaturesConfig
{
    [Column("k")]
    [PrimaryKey]
    public string K { get; set; }

    [Column("v")]
    public string V { get; set; }

}