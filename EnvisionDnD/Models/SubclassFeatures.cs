using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'subclass_features'.</summary>
/// <remarks>
/// // FK: feature_id -> features(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// // FK: subclass_id -> subclasses(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// </remarks>
[Table("subclass_features")]
public class SubclassFeatures
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("subclass_id")]
    // NOT NULL
    public long SubclassId { get; set; }

    [Column("feature_id")]
    // NOT NULL
    public long FeatureId { get; set; }

    [Column("level_required")]
    // NOT NULL
    // DEFAULT 3
    public long LevelRequired { get; set; }

}