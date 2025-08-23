using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'background_proficiencies'.</summary>
/// <remarks>
/// // FK: proficiency_id -> proficiencies(id) ON UPDATE NO ACTION ON DELETE NO ACTION MATCH NONE
/// // FK: background_id -> backgrounds(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// </remarks>
[Table("background_proficiencies")]
public class BackgroundProficiencies
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("background_id")]
    // NOT NULL
    public long BackgroundId { get; set; }

    [Column("proficiency_id")]
    // NOT NULL
    public long ProficiencyId { get; set; }

}