using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'species_features'.</summary>
/// <remarks>
/// // FK: feature_id -> features(id) ON UPDATE NO ACTION ON DELETE NO ACTION MATCH NONE
/// // FK: species_id -> species(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// </remarks>
[Table("species_features")]
public class SpeciesFeatures
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("species_id")]
    // NOT NULL
    public long SpeciesId { get; set; }

    [Column("feature_id")]
    // NOT NULL
    public long FeatureId { get; set; }

    [Column("min_level")]
    // NOT NULL
    // DEFAULT 1
    public long MinLevel { get; set; }

}