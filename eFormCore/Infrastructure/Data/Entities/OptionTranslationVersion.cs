// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.ComponentModel.DataAnnotations.Schema;

namespace Microting.eForm.Infrastructure.Data.Entities;

public class OptionTranslationVersion : BaseEntity
{
    public int OptionId { get; set; }

    public int LanguageId { get; set; }

    public string Name { get; set; }

    [ForeignKey("OptionTranslation")] public int OptionTranslationId { get; set; }

    public int? MicrotingUid { get; set; }
}