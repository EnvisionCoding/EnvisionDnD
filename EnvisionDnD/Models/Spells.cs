using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'spells'.</summary>
/// <remarks>
/// // FK: damage_type_id -> damage_types(id) ON UPDATE NO ACTION ON DELETE NO ACTION MATCH NONE
/// // FK: save_ability_id -> abilities(id) ON UPDATE NO ACTION ON DELETE NO ACTION MATCH NONE
/// // FK: school_id -> schools(id) ON UPDATE NO ACTION ON DELETE NO ACTION MATCH NONE
/// </remarks>
[Table("spells")]
public class Spells
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("name")]
    // NOT NULL
    public string Name { get; set; }

    [Column("level")]
    // NOT NULL
    public long Level { get; set; }

    [Column("school_id")]
    // NOT NULL
    public long SchoolId { get; set; }

    [Column("casting_time")]
    // NOT NULL
    public string CastingTime { get; set; }

    [Column("range")]
    // NOT NULL
    public string Range { get; set; }

    [Column("components")]
    public string Components { get; set; }

    [Column("duration")]
    // NOT NULL
    public string Duration { get; set; }

    [Column("concentration")]
    // NOT NULL
    // DEFAULT 0
    public long Concentration { get; set; }

    [Column("ritual")]
    // NOT NULL
    // DEFAULT 0
    public long Ritual { get; set; }

    [Column("description")]
    // NOT NULL
    public string Description { get; set; }

    [Column("attack_save")]
    public string AttackSave { get; set; }

    [Column("save_ability_id")]
    public long? SaveAbilityId { get; set; }

    [Column("damage_type_id")]
    public long? DamageTypeId { get; set; }

}