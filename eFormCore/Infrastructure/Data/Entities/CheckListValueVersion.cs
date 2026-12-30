// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.ComponentModel.DataAnnotations;

namespace Microting.eForm.Infrastructure.Data.Entities;

public class CheckListValueVersion : BaseEntity
{
    public int? CheckListValueId { get; set; }

    [StringLength(255)] public string Status { get; set; }

    public int? UserId { get; set; }

    public int? CaseId { get; set; }

    public int? CheckListId { get; set; }

    public int? CheckListDuplicateId { get; set; }
}