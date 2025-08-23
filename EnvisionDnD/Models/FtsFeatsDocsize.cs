using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'fts_feats_docsize'.</summary>
[Table("fts_feats_docsize")]
public class FtsFeatsDocsize
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("sz")]
    public byte[] Sz { get; set; }

}