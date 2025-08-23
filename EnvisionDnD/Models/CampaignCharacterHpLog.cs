using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'campaign_character_hp_log'.</summary>
/// <remarks>
/// // FK: class_id -> classes(id) ON UPDATE NO ACTION ON DELETE NO ACTION MATCH NONE
/// // FK: campaign_character_id -> campaign_characters(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// </remarks>
[Table("campaign_character_hp_log")]
public class CampaignCharacterHpLog
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("campaign_character_id")]
    // NOT NULL
    public long CampaignCharacterId { get; set; }

    [Column("class_id")]
    // NOT NULL
    public long ClassId { get; set; }

    [Column("character_level")]
    // NOT NULL
    public long CharacterLevel { get; set; }

    [Column("hp_gained")]
    // NOT NULL
    public long HpGained { get; set; }

    [Column("con_mod_at_level")]
    // NOT NULL
    public long ConModAtLevel { get; set; }

}