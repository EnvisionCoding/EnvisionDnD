using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'fts_feats_data'.</summary>
[Table("fts_feats_data")]
public class FtsFeatsData
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("block")]
    public byte[] Block { get; set; }

}