using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'ability_point_buy_allocations'.</summary>
/// <remarks>
/// // FK: ability_id -> abilities(id) ON UPDATE NO ACTION ON DELETE NO ACTION MATCH NONE
/// // FK: template_id -> character_templates(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// </remarks>
[Table("ability_point_buy_allocations")]
public class AbilityPointBuyAllocations
{
    [Column("template_id")]
    [PrimaryKey]
    public long TemplateId { get; set; }

    [Column("ability_id")]
    [PrimaryKey]
    public long AbilityId { get; set; }

    [Column("score")]
    // NOT NULL
    public long Score { get; set; }

}