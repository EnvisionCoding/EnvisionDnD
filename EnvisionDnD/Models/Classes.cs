using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'classes'.</summary>
/// <remarks>
/// // FK: default_spell_ability_id -> abilities(id) ON UPDATE NO ACTION ON DELETE NO ACTION MATCH NONE
/// </remarks>
[Table("classes")]
public class Classes
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("name")]
    // NOT NULL
    public string Name { get; set; }

    [Column("hit_die")]
    // NOT NULL
    public long HitDie { get; set; }

    [Column("spellcasting_progression")]
    // NOT NULL
    public string SpellcastingProgression { get; set; }

    [Column("spell_preparation")]
    // NOT NULL
    public string SpellPreparation { get; set; }

    [Column("default_spell_ability_id")]
    public long? DefaultSpellAbilityId { get; set; }

    [Column("notes")]
    public string Notes { get; set; }

}