using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'alignments'.</summary>
[Table("alignments")]
public class Alignments
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("name")]
    // NOT NULL
    public string Name { get; set; }

}