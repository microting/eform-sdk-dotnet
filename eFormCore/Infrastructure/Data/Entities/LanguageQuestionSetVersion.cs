// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.ComponentModel.DataAnnotations.Schema;

namespace Microting.eForm.Infrastructure.Data.Entities;

public class LanguageQuestionSetVersion : BaseEntity
{
    public int LanguageId { get; set; }

    public int QuestionSetId { get; set; }

    [ForeignKey("LanguageQuestionSet")] public int LanguageQuestionSetId { get; set; }

    public virtual LanguageQuestionSet LanguageQuestionSet { get; set; }

    public int? MicrotingUid { get; set; }
}