using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'choice_pack_options'.</summary>
/// <remarks>
/// // FK: proficiency_id -> proficiencies(id) ON UPDATE NO ACTION ON DELETE NO ACTION MATCH NONE
/// // FK: pack_id -> choice_packs(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// </remarks>
[Table("choice_pack_options")]
public class ChoicePackOptions
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("pack_id")]
    // NOT NULL
    public long PackId { get; set; }

    [Column("proficiency_id")]
    // NOT NULL
    public long ProficiencyId { get; set; }

}