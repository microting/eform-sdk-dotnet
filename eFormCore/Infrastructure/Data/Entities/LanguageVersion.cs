// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.ComponentModel.DataAnnotations.Schema;

namespace Microting.eForm.Infrastructure.Data.Entities;

public class LanguageVersion : BaseEntity
{
    public string Name { get; set; }

    public string LanguageCode { get; set; }

    public bool IsActive { get; set; } = true;

    [ForeignKey("Language")] public int LanguageId { get; set; }

    public virtual Language Language { get; set; }
}