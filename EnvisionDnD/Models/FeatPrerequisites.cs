using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'feat_prerequisites'.</summary>
/// <remarks>
/// // FK: other_feat_id -> feats(id) ON UPDATE NO ACTION ON DELETE NO ACTION MATCH NONE
/// // FK: class_id -> classes(id) ON UPDATE NO ACTION ON DELETE NO ACTION MATCH NONE
/// // FK: ability_id -> abilities(id) ON UPDATE NO ACTION ON DELETE NO ACTION MATCH NONE
/// // FK: feat_id -> feats(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// </remarks>
[Table("feat_prerequisites")]
public class FeatPrerequisites
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("feat_id")]
    // NOT NULL
    public long FeatId { get; set; }

    [Column("group_key")]
    // NOT NULL
    // DEFAULT 'A'
    public string GroupKey { get; set; }

    [Column("kind")]
    // NOT NULL
    public string Kind { get; set; }

    [Column("level_min")]
    public long? LevelMin { get; set; }

    [Column("ability_id")]
    public long? AbilityId { get; set; }

    [Column("min_score")]
    public long? MinScore { get; set; }

    [Column("class_id")]
    public long? ClassId { get; set; }

    [Column("min_class_level")]
    public long? MinClassLevel { get; set; }

    [Column("other_feat_id")]
    public long? OtherFeatId { get; set; }

    [Column("custom_text")]
    public string CustomText { get; set; }

}