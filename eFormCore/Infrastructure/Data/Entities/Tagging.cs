// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.ComponentModel.DataAnnotations.Schema;

namespace Microting.eForm.Infrastructure.Data.Entities;

public class Tagging : PnBase
{
    [ForeignKey("Tag")] public int? TagId { get; set; }

    [ForeignKey("CheckList")] public int? CheckListId { get; set; }

    public int? TaggerId { get; set; } // this will refer to some user Id.

    public virtual Tag Tag { get; set; }

    public virtual CheckList CheckList { get; set; }
}