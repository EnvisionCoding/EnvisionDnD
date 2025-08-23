using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'lineage_features'.</summary>
/// <remarks>
/// // FK: feature_id -> features(id) ON UPDATE NO ACTION ON DELETE NO ACTION MATCH NONE
/// // FK: lineage_id -> lineages(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// </remarks>
[Table("lineage_features")]
public class LineageFeatures
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("lineage_id")]
    // NOT NULL
    public long LineageId { get; set; }

    [Column("feature_id")]
    // NOT NULL
    public long FeatureId { get; set; }

    [Column("min_level")]
    // NOT NULL
    // DEFAULT 1
    public long MinLevel { get; set; }

}