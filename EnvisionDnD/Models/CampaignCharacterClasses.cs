using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'campaign_character_classes'.</summary>
/// <remarks>
/// // FK: subclass_id -> subclasses(id) ON UPDATE NO ACTION ON DELETE NO ACTION MATCH NONE
/// // FK: class_id -> classes(id) ON UPDATE NO ACTION ON DELETE NO ACTION MATCH NONE
/// // FK: campaign_character_id -> campaign_characters(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// </remarks>
[Table("campaign_character_classes")]
public class CampaignCharacterClasses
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

    [Column("subclass_id")]
    public long? SubclassId { get; set; }

    [Column("level")]
    // NOT NULL
    public long Level { get; set; }

}