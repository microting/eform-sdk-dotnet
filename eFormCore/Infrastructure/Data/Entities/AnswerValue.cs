// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.ComponentModel.DataAnnotations.Schema;

namespace Microting.eForm.Infrastructure.Data.Entities;

public class AnswerValue : PnBase
{
    [ForeignKey("Answer")] public int AnswerId { get; set; }

    [ForeignKey("Question")] public int QuestionId { get; set; }

    [ForeignKey("Option")] public int OptionId { get; set; }

    public string Value { get; set; }

    public int? MicrotingUid { get; set; }

    public virtual Answer Answer { get; set; }

    public virtual Question Question { get; set; }

    public virtual Option Option { get; set; }
}