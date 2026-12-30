// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.ComponentModel.DataAnnotations.Schema;

namespace Microting.eForm.Infrastructure.Data.Entities;

public class CheckListSite : PnBase
{
    [ForeignKey("Site")] public int? SiteId { get; set; }

    [ForeignKey("CheckList")] public int? CheckListId { get; set; }

    public int MicrotingUid { get; set; }

    public int LastCheckId { get; set; }

    [ForeignKey("Folder")] public int? FolderId { get; set; }

    public virtual Site Site { get; set; }

    public virtual CheckList CheckList { get; set; }

    public virtual Folder Folder { get; set; }
    public int? ServerStatus { get; set; }
}