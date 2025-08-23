using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'class_features'.</summary>
/// <remarks>
/// // FK: feature_id -> features(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// // FK: class_id -> classes(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// </remarks>
[Table("class_features")]
public class ClassFeatures
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("class_id")]
    // NOT NULL
    public long ClassId { get; set; }

    [Column("feature_id")]
    // NOT NULL
    public long FeatureId { get; set; }

    [Column("level_required")]
    // NOT NULL
    // DEFAULT 1
    public long LevelRequired { get; set; }

}