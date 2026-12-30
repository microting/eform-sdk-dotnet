// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.ComponentModel.DataAnnotations.Schema;

namespace Microting.eForm.Infrastructure.Data.Entities;

public class SiteWorker : PnBase
{
    [ForeignKey("site")] public int? SiteId { get; set; }

    [ForeignKey("worker")] public int? WorkerId { get; set; }

    public int? MicrotingUid { get; set; }

    public virtual Site Site { get; set; }

    public virtual Worker Worker { get; set; }
}