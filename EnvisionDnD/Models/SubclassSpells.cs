using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'subclass_spells'.</summary>
/// <remarks>
/// // FK: spell_id -> spells(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// // FK: subclass_id -> subclasses(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// </remarks>
[Table("subclass_spells")]
public class SubclassSpells
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("subclass_id")]
    // NOT NULL
    public long SubclassId { get; set; }

    [Column("spell_id")]
    // NOT NULL
    public long SpellId { get; set; }

    [Column("level_required")]
    public long? LevelRequired { get; set; }

}