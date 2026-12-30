// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.eForm.Infrastructure.Data.Entities;

public class CaseExcludedFieldVersion : BaseEntity
{
    public int CaseExcludedFieldId { get; set; }

    public int CaseId { get; set; }

    public int FieldId { get; set; }
}
