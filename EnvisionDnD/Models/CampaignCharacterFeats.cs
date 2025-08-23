using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'campaign_character_feats'.</summary>
/// <remarks>
/// // FK: feat_id -> feats(id) ON UPDATE NO ACTION ON DELETE NO ACTION MATCH NONE
/// // FK: campaign_character_id -> campaign_characters(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// </remarks>
[Table("campaign_character_feats")]
public class CampaignCharacterFeats
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("campaign_character_id")]
    // NOT NULL
    public long CampaignCharacterId { get; set; }

    [Column("feat_id")]
    // NOT NULL
    public long FeatId { get; set; }

    [Column("taken_at_level")]
    // NOT NULL
    public long TakenAtLevel { get; set; }

}