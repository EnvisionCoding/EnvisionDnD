using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'armor'.</summary>
/// <remarks>
/// // FK: item_id -> items(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// </remarks>
[Table("armor")]
public class Armor
{
    [Column("item_id")]
    [PrimaryKey, AutoIncrement]
    public long? ItemId { get; set; }

    [Column("armor_group")]
    // NOT NULL
    public string ArmorGroup { get; set; }

    [Column("base_ac")]
    // NOT NULL
    public long BaseAc { get; set; }

    [Column("dex_cap")]
    public long? DexCap { get; set; }

    [Column("min_str")]
    public long? MinStr { get; set; }

    [Column("stealth_disadvantage")]
    // NOT NULL
    // DEFAULT 0
    public long StealthDisadvantage { get; set; }

}