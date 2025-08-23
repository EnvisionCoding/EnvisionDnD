using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'feat_features'.</summary>
/// <remarks>
/// // FK: feature_id -> features(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// // FK: feat_id -> feats(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// </remarks>
[Table("feat_features")]
public class FeatFeatures
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("feat_id")]
    // NOT NULL
    public long FeatId { get; set; }

    [Column("feature_id")]
    // NOT NULL
    public long FeatureId { get; set; }

    [Column("min_level")]
    // NOT NULL
    // DEFAULT 1
    public long MinLevel { get; set; }

}