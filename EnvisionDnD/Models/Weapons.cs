using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'weapons'.</summary>
/// <remarks>
/// // FK: damage_type_id -> damage_types(id) ON UPDATE NO ACTION ON DELETE NO ACTION MATCH NONE
/// // FK: item_id -> items(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// </remarks>
[Table("weapons")]
public class Weapons
{
    [Column("item_id")]
    [PrimaryKey, AutoIncrement]
    public long? ItemId { get; set; }

    [Column("weapon_group")]
    // NOT NULL
    public string WeaponGroup { get; set; }

    [Column("damage_dice")]
    // NOT NULL
    public string DamageDice { get; set; }

    [Column("damage_type_id")]
    // NOT NULL
    public long DamageTypeId { get; set; }

    [Column("properties")]
    public string Properties { get; set; }

}