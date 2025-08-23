using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'fts_features'.</summary>
[Table("fts_features")]
public class FtsFeatures
{
    [Column("name")]
    public string Name { get; set; }

    [Column("description")]
    public string Description { get; set; }

}