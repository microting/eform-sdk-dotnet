// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using Microsoft.EntityFrameworkCore;

namespace Microting.eForm.Infrastructure.Data.Entities;

[Index(nameof(CaseId), nameof(FieldId), IsUnique = true)]
public class CaseExcludedField : PnBase
{
    public int CaseId { get; set; }

    public int FieldId { get; set; }
}
