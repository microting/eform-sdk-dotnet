// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.ComponentModel.DataAnnotations.Schema;

namespace Microting.eForm.Infrastructure.Data.Entities;

public class QuestionTranslationVersion : BaseEntity
{
    public int QuestionId { get; set; }

    public int LanguageId { get; set; }

    public string Name { get; set; }

    [ForeignKey("QuestionTranslation")] public int QuestionTranslationId { get; set; }

    public virtual QuestionTranslation QuestionTranslation { get; set; }

    public int? MicrotingUid { get; set; }
}