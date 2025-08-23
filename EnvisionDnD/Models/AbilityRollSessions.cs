using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'ability_roll_sessions'.</summary>
/// <remarks>
/// // FK: template_id -> character_templates(id) ON UPDATE NO ACTION ON DELETE SET NULL MATCH NONE
/// </remarks>
[Table("ability_roll_sessions")]
public class AbilityRollSessions
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("template_id")]
    public long? TemplateId { get; set; }

    [Column("method")]
    // NOT NULL
    public string Method { get; set; }

    [Column("created_at")]
    // NOT NULL
    // DEFAULT datetime('now')
    public string CreatedAt { get; set; }

    [Column("chosen_set_label")]
    public string ChosenSetLabel { get; set; }

}