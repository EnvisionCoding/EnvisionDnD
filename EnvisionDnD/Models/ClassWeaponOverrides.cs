using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'class_weapon_overrides'.</summary>
/// <remarks>
/// // FK: item_id -> items(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// // FK: class_id -> classes(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// </remarks>
[Table("class_weapon_overrides")]
public class ClassWeaponOverrides
{
    [Column("class_id")]
    [PrimaryKey]
    public long ClassId { get; set; }

    [Column("item_id")]
    [PrimaryKey]
    public long ItemId { get; set; }

}