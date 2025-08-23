using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'class_proficiencies'.</summary>
/// <remarks>
/// // FK: proficiency_id -> proficiencies(id) ON UPDATE NO ACTION ON DELETE NO ACTION MATCH NONE
/// // FK: class_id -> classes(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// </remarks>
[Table("class_proficiencies")]
public class ClassProficiencies
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("class_id")]
    // NOT NULL
    public long ClassId { get; set; }

    [Column("proficiency_id")]
    // NOT NULL
    public long ProficiencyId { get; set; }

}