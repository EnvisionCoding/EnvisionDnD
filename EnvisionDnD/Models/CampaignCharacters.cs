using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'campaign_characters'.</summary>
/// <remarks>
/// // FK: template_id -> character_templates(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// // FK: campaign_id -> campaigns(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// </remarks>
[Table("campaign_characters")]
public class CampaignCharacters
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("campaign_id")]
    // NOT NULL
    public long CampaignId { get; set; }

    [Column("template_id")]
    // NOT NULL
    public long TemplateId { get; set; }

    [Column("character_name")]
    // NOT NULL
    public string CharacterName { get; set; }

    [Column("created_at")]
    // NOT NULL
    // DEFAULT datetime('now')
    public string CreatedAt { get; set; }

}