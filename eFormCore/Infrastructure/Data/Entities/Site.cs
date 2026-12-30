// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Microting.eForm.Infrastructure.Data.Entities;

public class Site : PnBase
{
    public Site()
    {
        Cases = new HashSet<Case>();
        Units = new HashSet<Unit>();
        SiteWorkers = new HashSet<SiteWorker>();
        CheckListSites = new HashSet<CheckListSite>();
        SiteTags = new List<SiteTag>();
    }

    [StringLength(255)] public string Name { get; set; }

    public int? MicrotingUid { get; set; }

    [ForeignKey("Language")] public int LanguageId { get; set; }

    public int SearchableEntityItemId { get; set; }

    public int SelectableEntityItemId { get; set; }

    public bool IsLocked { get; set; }

    public virtual ICollection<Case> Cases { get; set; }

    public virtual ICollection<Unit> Units { get; set; }

    public virtual ICollection<SiteWorker> SiteWorkers { get; set; }

    public virtual ICollection<CheckListSite> CheckListSites { get; set; }

    public virtual ICollection<SiteTag> SiteTags { get; set; }

    public static async Task AddLanguage(MicrotingDbContext dbContext)
    {
        List<Site> sites = await dbContext.Sites.ToListAsync();
        Language language = await dbContext.Languages
            .FirstAsync(x => x.LanguageCode == "da");
        foreach (Site site in sites)
        {
            if (site.LanguageId == 0)
            {
                site.LanguageId = language.Id;
                await site.Update(dbContext);
            }
        }
    }
}