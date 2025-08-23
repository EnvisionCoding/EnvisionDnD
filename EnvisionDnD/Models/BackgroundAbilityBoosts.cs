using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'background_ability_boosts'.</summary>
/// <remarks>
/// // FK: ability_id -> abilities(id) ON UPDATE NO ACTION ON DELETE NO ACTION MATCH NONE
/// // FK: background_id -> backgrounds(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// </remarks>
[Table("background_ability_boosts")]
public class BackgroundAbilityBoosts
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("background_id")]
    // NOT NULL
    public long BackgroundId { get; set; }

    [Column("ability_id")]
    // NOT NULL
    public long AbilityId { get; set; }

    [Column("amount")]
    // NOT NULL
    public long Amount { get; set; }

}