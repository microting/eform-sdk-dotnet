// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.


using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Microting.eForm.Infrastructure.Data.Entities;

public class AnswerVersion : BaseEntity
{
    public int? UnitId { get; set; }

    public int SiteId { get; set; }

    public int AnswerDuration { get; set; }

    public int LanguageId { get; set; }

    public int? SurveyConfigurationId { get; set; }

    public DateTime FinishedAt { get; set; }

    public int QuestionSetId { get; set; }

    public bool UtcAdjusted { get; set; }

    public string TimeZone { get; set; }

    [ForeignKey("answer")] public int AnswerId { get; set; }

    public int? MicrotingUid { get; set; }
}