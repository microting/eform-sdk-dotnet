// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.ComponentModel.DataAnnotations.Schema;

namespace Microting.eForm.Infrastructure.Data.Entities;

public class QuestionTranslation : PnBase
{
    [ForeignKey("question")] public int QuestionId { get; set; }

    [ForeignKey("language")] public int LanguageId { get; set; }

    public string Name { get; set; }

    public virtual Question Question { get; set; }

    public virtual Language Language { get; set; }

    public int? MicrotingUid { get; set; }
}