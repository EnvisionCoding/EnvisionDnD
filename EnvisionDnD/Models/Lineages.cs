using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'lineages'.</summary>
/// <remarks>
/// // FK: species_id -> species(id) ON UPDATE NO ACTION ON DELETE CASCADE MATCH NONE
/// </remarks>
[Table("lineages")]
public class Lineages
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("species_id")]
    // NOT NULL
    public long SpeciesId { get; set; }

    [Column("name")]
    // NOT NULL
    public string Name { get; set; }

}