using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'spell_slot_progression'.</summary>
[Table("spell_slot_progression")]
public class SpellSlotProgression
{
    [Column("effective_caster_level")]
    [PrimaryKey, AutoIncrement]
    public long? EffectiveCasterLevel { get; set; }

    [Column("slots_1")]
    public long? Slots1 { get; set; }

    [Column("slots_2")]
    public long? Slots2 { get; set; }

    [Column("slots_3")]
    public long? Slots3 { get; set; }

    [Column("slots_4")]
    public long? Slots4 { get; set; }

    [Column("slots_5")]
    public long? Slots5 { get; set; }

    [Column("slots_6")]
    public long? Slots6 { get; set; }

    [Column("slots_7")]
    public long? Slots7 { get; set; }

    [Column("slots_8")]
    public long? Slots8 { get; set; }

    [Column("slots_9")]
    public long? Slots9 { get; set; }

}