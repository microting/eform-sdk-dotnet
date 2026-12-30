// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.ComponentModel.DataAnnotations.Schema;

namespace Microting.eForm.Infrastructure.Data.Entities;

public class AnswerValueVersion : BaseEntity
{
    public int AnswerId { get; set; }

    public int QuestionId { get; set; }

    public int OptionId { get; set; }

    public string Value { get; set; }

    [ForeignKey("answer_value")] public int AnswerValueId { get; set; }

    public int? MicrotingUid { get; set; }

    public virtual AnswerValue AnswerValue { get; set; }
}