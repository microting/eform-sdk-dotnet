// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.ComponentModel.DataAnnotations.Schema;

namespace Microting.eForm.Infrastructure.Data.Entities;

public class QuestionVersion : BaseEntity
{
    public int QuestionSetId { get; set; }

    public string QuestionType { get; set; }

    public int Minimum { get; set; }

    public int Maximum { get; set; }

    public string Type { get; set; }

    public int RefId { get; set; }

    public int QuestionIndex { get; set; }

    public bool Image { get; set; }

    public int ContinuousQuestionId { get; set; }

    public string ImagePosition { get; set; }

    public bool Prioritised { get; set; }

    public bool BackButtonEnabled { get; set; }

    public string FontSize { get; set; }

    public int MinDuration { get; set; }

    public int MaxDuration { get; set; }

    public bool ValidDisplay { get; set; }

    [ForeignKey("question")] public int QuestionId { get; set; }

    public virtual Question Question { get; set; }

    public int? MicrotingUid { get; set; }
}