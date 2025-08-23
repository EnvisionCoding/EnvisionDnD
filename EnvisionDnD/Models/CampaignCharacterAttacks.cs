using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'campaign_character_attacks'.</summary>
/// <remarks>
/// // FK: damage_type_id -> damage_types(id) ON UPDATE NO ACTION ON DELETE NO ACTION MATCH NONE
/// // FK: ability_id -> abilities(id) ON UPDATE NO ACTION ON DELETE NO ACTION MATCH NONE
/// // FK: campaign_character_id -> campaign_characters(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// </remarks>
[Table("campaign_character_attacks")]
public class CampaignCharacterAttacks
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("campaign_character_id")]
    // NOT NULL
    public long CampaignCharacterId { get; set; }

    [Column("name")]
    // NOT NULL
    public string Name { get; set; }

    [Column("ability_id")]
    public long? AbilityId { get; set; }

    [Column("proficient")]
    // NOT NULL
    // DEFAULT 1
    public long Proficient { get; set; }

    [Column("damage_dice")]
    public string DamageDice { get; set; }

    [Column("damage_type_id")]
    public long? DamageTypeId { get; set; }

    [Column("notes")]
    public string Notes { get; set; }

}