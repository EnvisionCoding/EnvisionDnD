
namespace EnvisionDnD.Services
{
    public class CampaignListItem
    {
        public long CampaignCharacterId { get; set; }

        public string Name { get; set; } = string.Empty;

        public int Level { get; set; }

        public DateTime? LastPlayedAt { get; set; }

        public string LastPlayedLabel =>
            LastPlayedAt?.ToLocalTime().ToString("MMM d, yyyy") ?? "Never";
    }

    public class CampaignService
    {
        private readonly DatabaseService _db;

        public CampaignService(DatabaseService db) => _db = db;


        /// Returns all campaigns for a given character template, newest first.
        /// Assumes campaign_characters has created_at and optionally updated_at.
        public async Task<List<CampaignListItem>> GetCampaignsForTemplateAsync(long templateId)
        {
            var conn = await _db.GetConnectionAsync();

            var sql = @"
                WITH levels AS (
                  SELECT
                    ccc.campaign_character_id      AS cc_id,
                    SUM(ccc.level)                 AS lvl
                  FROM campaign_character_classes ccc
                  GROUP BY ccc.campaign_character_id
                )
                SELECT
                  cc.id                             AS CampaignCharacterId,
                  c.name                            AS Name,
                  IFNULL(l.lvl, 0)                  AS Level,
                  -- Treat 'last played' as updated_at if present, else created_at
                  DATETIME(COALESCE(cc.updated_at, cc.created_at)) AS LastPlayedAt
                FROM campaign_characters cc
                JOIN campaigns c ON c.id = cc.campaign_id
                LEFT JOIN levels l ON l.cc_id = cc.id
                WHERE cc.template_id = ?
                ORDER BY COALESCE(cc.updated_at, cc.created_at) DESC, cc.id DESC;
            ";

            // Map to an intermediate type to parse the date safely
            var rows = await conn.QueryAsync<_Row>(sql, templateId);

            var list = new List<CampaignListItem>();
            foreach (var r in rows)
            {
                DateTime? last = null;
                if (!string.IsNullOrWhiteSpace(r.LastPlayedAt))
                {
                    if (DateTime.TryParse(r.LastPlayedAt, out var dt))
                        last = DateTime.SpecifyKind(dt, DateTimeKind.Utc);
                }

                list.Add(new CampaignListItem
                {
                    CampaignCharacterId = r.CampaignCharacterId,
                    Name = r.Name ?? string.Empty,
                    Level = r.Level,
                    LastPlayedAt = last
                });
            }

            return list;
        }

        private class _Row
        {
            public long CampaignCharacterId { get; set; }
            public string? Name { get; set; }
            public int Level { get; set; }
            public string? LastPlayedAt { get; set; }
        }
    }
}
