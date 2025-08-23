using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'campaign_character_ability_overrides'.</summary>
/// <remarks>
/// // FK: ability_id -> abilities(id) ON UPDATE NO ACTION ON DELETE NO ACTION MATCH NONE
/// // FK: campaign_character_id -> campaign_characters(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// </remarks>
[Table("campaign_character_ability_overrides")]
public class CampaignCharacterAbilityOverrides
{
    [Column("campaign_character_id")]
    [PrimaryKey]
    public long CampaignCharacterId { get; set; }

    [Column("ability_id")]
    [PrimaryKey]
    public long AbilityId { get; set; }

    [Column("score")]
    // NOT NULL
    public long Score { get; set; }

}