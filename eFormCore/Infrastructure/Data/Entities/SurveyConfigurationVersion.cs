// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Microting.eForm.Infrastructure.Data.Entities;

public class SurveyConfigurationVersion : BaseEntity
{
    public DateTime Start { get; set; }

    public DateTime Stop { get; set; }

    public int TimeToLive { get; set; }

    public string Name { get; set; }

    public int TimeOut { get; set; }

    public int QuestionSetId { get; set; }

    [ForeignKey("SurveyConfiguration")] public int SurveyConfigurationId { get; set; }

    public virtual SurveyConfiguration SurveyConfiguration { get; set; }

    public int? MicrotingUid { get; set; }
}