using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'pact_slot_progression'.</summary>
[Table("pact_slot_progression")]
public class PactSlotProgression
{
    [Column("warlock_level")]
    [PrimaryKey, AutoIncrement]
    public long? WarlockLevel { get; set; }

    [Column("slots")]
    // NOT NULL
    public long Slots { get; set; }

    [Column("slot_level")]
    // NOT NULL
    public long SlotLevel { get; set; }

}