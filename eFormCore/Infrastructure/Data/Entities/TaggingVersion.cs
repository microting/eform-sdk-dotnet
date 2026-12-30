// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.eForm.Infrastructure.Data.Entities;

public class TaggingVersion : BaseEntity
{
    public int? TagId { get; set; }

    public int? CheckListId { get; set; }

    public int? TaggerId { get; set; } // this will refer to some user id.

    public int? TaggingId { get; set; }
}