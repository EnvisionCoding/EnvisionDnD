using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'campaign_character_inventory'.</summary>
/// <remarks>
/// // FK: item_id -> items(id) ON UPDATE NO ACTION ON DELETE NO ACTION MATCH NONE
/// // FK: campaign_character_id -> campaign_characters(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// </remarks>
[Table("campaign_character_inventory")]
public class CampaignCharacterInventory
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("campaign_character_id")]
    // NOT NULL
    public long CampaignCharacterId { get; set; }

    [Column("item_id")]
    // NOT NULL
    public long ItemId { get; set; }

    [Column("quantity")]
    // NOT NULL
    // DEFAULT 1
    public long Quantity { get; set; }

    [Column("is_equipped")]
    // NOT NULL
    // DEFAULT 0
    public long IsEquipped { get; set; }

}