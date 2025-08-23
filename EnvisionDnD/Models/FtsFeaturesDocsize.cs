using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'fts_features_docsize'.</summary>
[Table("fts_features_docsize")]
public class FtsFeaturesDocsize
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("sz")]
    public byte[] Sz { get; set; }

}