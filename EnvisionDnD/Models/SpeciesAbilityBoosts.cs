using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'species_ability_boosts'.</summary>
/// <remarks>
/// // FK: ability_id -> abilities(id) ON UPDATE NO ACTION ON DELETE NO ACTION MATCH NONE
/// // FK: lineage_id -> lineages(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// // FK: species_id -> species(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// </remarks>
[Table("species_ability_boosts")]
public class SpeciesAbilityBoosts
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("species_id")]
    public long? SpeciesId { get; set; }

    [Column("lineage_id")]
    public long? LineageId { get; set; }

    [Column("ability_id")]
    // NOT NULL
    public long AbilityId { get; set; }

    [Column("amount")]
    // NOT NULL
    public long Amount { get; set; }

}