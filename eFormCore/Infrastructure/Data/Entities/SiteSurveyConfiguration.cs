// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.ComponentModel.DataAnnotations.Schema;

namespace Microting.eForm.Infrastructure.Data.Entities;

public class SiteSurveyConfiguration : PnBase
{
    [ForeignKey("Site")] public int SiteId { get; set; }

    [ForeignKey("SurveyConfiguration")] public int SurveyConfigurationId { get; set; }

    public virtual Site Site { get; set; }

    public virtual SurveyConfiguration SurveyConfiguration { get; set; }

    public int? MicrotingUid { get; set; }
}