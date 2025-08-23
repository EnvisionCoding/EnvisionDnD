using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'class_spells'.</summary>
/// <remarks>
/// // FK: spell_id -> spells(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// // FK: class_id -> classes(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// </remarks>
[Table("class_spells")]
public class ClassSpells
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("class_id")]
    // NOT NULL
    public long ClassId { get; set; }

    [Column("spell_id")]
    // NOT NULL
    public long SpellId { get; set; }

}