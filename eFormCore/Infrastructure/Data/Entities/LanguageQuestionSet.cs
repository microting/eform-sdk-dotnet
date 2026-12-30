// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.ComponentModel.DataAnnotations.Schema;

namespace Microting.eForm.Infrastructure.Data.Entities;

public class LanguageQuestionSet : PnBase
{
    [ForeignKey("Language")] public int LanguageId { get; set; }

    [ForeignKey("QuestionSet")] public int QuestionSetId { get; set; }

    public virtual QuestionSet QuestionSet { get; set; }

    public virtual Language Language { get; set; }

    public int? MicrotingUid { get; set; }
}