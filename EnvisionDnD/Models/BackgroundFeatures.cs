using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'background_features'.</summary>
/// <remarks>
/// // FK: feature_id -> features(id) ON UPDATE NO ACTION ON DELETE NO ACTION MATCH NONE
/// // FK: background_id -> backgrounds(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// </remarks>
[Table("background_features")]
public class BackgroundFeatures
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("background_id")]
    // NOT NULL
    public long BackgroundId { get; set; }

    [Column("feature_id")]
    // NOT NULL
    public long FeatureId { get; set; }

}