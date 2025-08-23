using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'campaign_character_proficiencies'.</summary>
/// <remarks>
/// // FK: proficiency_id -> proficiencies(id) ON UPDATE NO ACTION ON DELETE NO ACTION MATCH NONE
/// // FK: campaign_character_id -> campaign_characters(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// </remarks>
[Table("campaign_character_proficiencies")]
public class CampaignCharacterProficiencies
{
    [Column("campaign_character_id")]
    [PrimaryKey]
    public long CampaignCharacterId { get; set; }

    [Column("proficiency_id")]
    [PrimaryKey]
    public long ProficiencyId { get; set; }

    [Column("source_type")]
    [PrimaryKey]
    // DEFAULT 'other'
    public string SourceType { get; set; }

    [Column("source_id")]
    [PrimaryKey]
    // DEFAULT 0
    public long SourceId { get; set; }

    [Column("notes")]
    public string Notes { get; set; }

}