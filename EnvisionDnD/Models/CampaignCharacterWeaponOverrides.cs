using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'campaign_character_weapon_overrides'.</summary>
/// <remarks>
/// // FK: item_id -> items(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// // FK: campaign_character_id -> campaign_characters(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// </remarks>
[Table("campaign_character_weapon_overrides")]
public class CampaignCharacterWeaponOverrides
{
    [Column("campaign_character_id")]
    [PrimaryKey]
    public long CampaignCharacterId { get; set; }

    [Column("item_id")]
    [PrimaryKey]
    public long ItemId { get; set; }

    [Column("source_type")]
    // NOT NULL
    public string SourceType { get; set; }

    [Column("source_id")]
    public long? SourceId { get; set; }

    [Column("notes")]
    public string Notes { get; set; }

}