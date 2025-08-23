using SQLite;
using System;

namespace Dnd.Models;

/// <summary>Model for table 'campaigns'.</summary>
[Table("campaigns")]
public class Campaigns
{
    [Column("id")]
    [PrimaryKey, AutoIncrement]
    public long? Id { get; set; }

    [Column("name")]
    // NOT NULL
    public string Name { get; set; }

    [Column("description")]
    public string Description { get; set; }

    [Column("start_date")]
    public string StartDate { get; set; }

}