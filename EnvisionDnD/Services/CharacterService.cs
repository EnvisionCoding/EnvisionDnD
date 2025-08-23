using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SQLite;

namespace EnvisionDnD.Services
{
    public class CharacterListItem
    {
        public long Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Campaign { get; set; } = string.Empty;

        public List<string> Campaigns { get; set; } = new();

        public string Race { get; set; } = string.Empty;

        public string ClassName { get; set; } = string.Empty;

        public string MultiClassDisplay { get; set; } = string.Empty;

        public bool HasMultiClass => !string.IsNullOrWhiteSpace(MultiClassDisplay);
    }

    public class CharacterService
    {
        private readonly DatabaseService _db;

        public CharacterService(DatabaseService db)
        {
            _db = db;
        }

        public async Task<List<CharacterListItem>> GetCharactersAsync()
        {
            var conn = await _db.GetConnectionAsync();

            // We group by character template so a single "character" can be played in multiple campaigns.
            // We pick a display name from the most recently created campaign character, falling back to template name.
            // We compute primary/multiclass by summing levels across all campaign entries per template.
            // CampaignsCsv is comma-separated distinct names; split for future multi-chip UI.
            var sql = @"
WITH tmpl AS (
  SELECT t.id AS TemplateId,
         COALESCE((
           SELECT cc.character_name
           FROM campaign_characters cc
           WHERE cc.template_id = t.id
           ORDER BY cc.created_at DESC, cc.id DESC
           LIMIT 1
         ), t.name) AS DisplayName,
         s.name AS RaceName
  FROM character_templates t
  LEFT JOIN species s ON s.id = t.species_id
),
campaigns_by_tmpl AS (
  SELECT cc.template_id AS TemplateId,
         GROUP_CONCAT(DISTINCT c.name) AS CampaignsCsv
  FROM campaign_characters cc
  JOIN campaigns c ON c.id = cc.campaign_id
  GROUP BY cc.template_id
),
class_levels AS (
  SELECT cc.template_id AS TemplateId, ccc.class_id, SUM(ccc.level) AS total_lvl
  FROM campaign_character_classes ccc
  JOIN campaign_characters cc ON cc.id = ccc.campaign_character_id
  GROUP BY cc.template_id, ccc.class_id
),
ranked_classes AS (
  SELECT TemplateId, class_id, total_lvl,
         ROW_NUMBER() OVER (PARTITION BY TemplateId ORDER BY total_lvl DESC, class_id ASC) AS rn
  FROM class_levels
)
SELECT
  t.TemplateId      AS Id,
  t.DisplayName     AS Name,
  IFNULL(t.RaceName, '') AS Race,
  IFNULL((SELECT name FROM classes WHERE id = (SELECT class_id FROM ranked_classes rc WHERE rc.TemplateId = t.TemplateId AND rc.rn = 1)), '') AS ClassName,
  IFNULL((SELECT name FROM classes WHERE id = (SELECT class_id FROM ranked_classes rc WHERE rc.TemplateId = t.TemplateId AND rc.rn = 2)), '') AS MultiClassDisplay,
  IFNULL(c.CampaignsCsv, '') AS CampaignsCsv
FROM tmpl t
LEFT JOIN campaigns_by_tmpl c ON c.TemplateId = t.TemplateId
ORDER BY Name;";

            var raw = await conn.QueryAsync<RawRow>(sql);

            var list = new List<CharacterListItem>();
            foreach (var r in raw)
            {
                var campaigns = SplitCsvDistinct(r.CampaignsCsv);
                list.Add(new CharacterListItem
                {
                    Id = r.Id,
                    Name = r.Name ?? string.Empty,
                    Race = r.Race ?? string.Empty,
                    ClassName = r.ClassName ?? string.Empty,
                    MultiClassDisplay = r.MultiClassDisplay ?? string.Empty,
                    Campaigns = campaigns,
                    Campaign = campaigns.FirstOrDefault() ?? string.Empty
                });
            }

            return list;
        }

        private static List<string> SplitCsvDistinct(string? csv)
        {
            if (string.IsNullOrWhiteSpace(csv)) return new List<string>();
            return csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                      .Distinct(StringComparer.OrdinalIgnoreCase)
                      .OrderBy(s => s, StringComparer.OrdinalIgnoreCase)
                      .ToList();
        }

        private class RawRow
        {
            public long Id { get; set; }
            public string? Name { get; set; }
            public string? Race { get; set; }
            public string? ClassName { get; set; }
            public string? MultiClassDisplay { get; set; }
            public string? CampaignsCsv { get; set; }
        }
    }
}
