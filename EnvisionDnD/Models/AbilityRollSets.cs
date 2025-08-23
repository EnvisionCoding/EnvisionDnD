using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'ability_roll_sets'.</summary>
/// <remarks>
/// // FK: session_id -> ability_roll_sessions(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// </remarks>
[Table("ability_roll_sets")]
public class AbilityRollSets
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("session_id")]
    // NOT NULL
    public long SessionId { get; set; }

    [Column("set_label")]
    // NOT NULL
    public string SetLabel { get; set; }

    [Column("roll_index")]
    // NOT NULL
    public long RollIndex { get; set; }

    [Column("value")]
    // NOT NULL
    public long Value { get; set; }

}