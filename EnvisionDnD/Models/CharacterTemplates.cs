using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'character_templates'.</summary>
/// <remarks>
/// // FK: alignment_id -> alignments(id) ON UPDATE NO ACTION ON DELETE NO ACTION MATCH NONE
/// // FK: background_id -> backgrounds(id) ON UPDATE NO ACTION ON DELETE NO ACTION MATCH NONE
/// // FK: lineage_id -> lineages(id) ON UPDATE NO ACTION ON DELETE NO ACTION MATCH NONE
/// // FK: species_id -> species(id) ON UPDATE NO ACTION ON DELETE NO ACTION MATCH NONE
/// </remarks>
[Table("character_templates")]
public class CharacterTemplates
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("name")]
    // NOT NULL
    public string Name { get; set; }

    [Column("species_id")]
    // NOT NULL
    public long SpeciesId { get; set; }

    [Column("lineage_id")]
    public long? LineageId { get; set; }

    [Column("background_id")]
    public long? BackgroundId { get; set; }

    [Column("alignment_id")]
    public long? AlignmentId { get; set; }

    [Column("notes")]
    public string Notes { get; set; }

}