// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Microting.eForm.Infrastructure.Data.Entities;

[Index(nameof(TeamId), nameof(SiteId))]
public class TeamMember : PnBase
{
    [ForeignKey("Team")] public int TeamId { get; set; }

    [ForeignKey("Site")] public int SiteId { get; set; }

    public virtual Team Team { get; set; }

    public virtual Site Site { get; set; }
}
