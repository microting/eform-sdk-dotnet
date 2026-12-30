// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Microting.eForm.Infrastructure.Data.Entities;

public class SurveyConfiguration : PnBase
{
    public DateTime Start { get; set; }

    public DateTime Stop { get; set; }

    public int TimeToLive { get; set; }

    public string Name { get; set; }

    public int TimeOut { get; set; }

    [ForeignKey("QuestionSet")] public int QuestionSetId { get; set; }

    public int? MicrotingUid { get; set; }

    public virtual ICollection<SiteSurveyConfiguration> SiteSurveyConfigurations { get; set; }

    public virtual QuestionSet QuestionSet { get; set; }
}