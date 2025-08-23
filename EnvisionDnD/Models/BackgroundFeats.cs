using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'background_feats'.</summary>
/// <remarks>
/// // FK: feat_id -> feats(id) ON UPDATE NO ACTION ON DELETE NO ACTION MATCH NONE
/// // FK: background_id -> backgrounds(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// </remarks>
[Table("background_feats")]
public class BackgroundFeats
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("background_id")]
    // NOT NULL
    public long BackgroundId { get; set; }

    [Column("feat_id")]
    // NOT NULL
    public long FeatId { get; set; }

}