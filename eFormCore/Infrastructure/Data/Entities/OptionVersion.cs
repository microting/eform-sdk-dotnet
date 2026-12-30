// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.ComponentModel.DataAnnotations.Schema;

namespace Microting.eForm.Infrastructure.Data.Entities;

public class OptionVersion : BaseEntity
{
    public int? NextQuestionId { get; set; }

    public int Weight { get; set; }

    public int WeightValue { get; set; }

    public int ContinuousOptionId { get; set; }

    public int QuestionId { get; set; }

    public int OptionIndex { get; set; }

    [ForeignKey("Option")] public int OptionId { get; set; }

    public virtual Option Option { get; set; }

    public int? MicrotingUid { get; set; }

    public int DisplayIndex { get; set; }
}