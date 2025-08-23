using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'campaign_character_spells'.</summary>
/// <remarks>
/// // FK: spell_id -> spells(id) ON UPDATE NO ACTION ON DELETE NO ACTION MATCH NONE
/// // FK: class_id -> classes(id) ON UPDATE NO ACTION ON DELETE NO ACTION MATCH NONE
/// // FK: campaign_character_id -> campaign_characters(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// </remarks>
[Table("campaign_character_spells")]
public class CampaignCharacterSpells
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

    [Column("spell_id")]
    // NOT NULL
    public long SpellId { get; set; }

    [Column("is_prepared")]
    // NOT NULL
    // DEFAULT 0
    public long IsPrepared { get; set; }

}