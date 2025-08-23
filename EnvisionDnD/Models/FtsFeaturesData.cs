using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'fts_features_data'.</summary>
[Table("fts_features_data")]
public class FtsFeaturesData
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("block")]
    public byte[] Block { get; set; }

}