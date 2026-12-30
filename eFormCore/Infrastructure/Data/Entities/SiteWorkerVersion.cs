// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.eForm.Infrastructure.Data.Entities;

public class SiteWorkerVersion : BaseEntity
{
    public int? SiteId { get; set; }

    public int? WorkerId { get; set; }

    public int? MicrotingUid { get; set; }

    public int? SiteWorkerId { get; set; }
}