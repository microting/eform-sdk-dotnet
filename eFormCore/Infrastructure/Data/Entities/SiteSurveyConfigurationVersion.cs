// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.ComponentModel.DataAnnotations.Schema;

namespace Microting.eForm.Infrastructure.Data.Entities;

public class SiteSurveyConfigurationVersion : BaseEntity
{
    public int SiteId { get; set; }

    public int SurveyConfigurationId { get; set; }

    [ForeignKey("SiteSurveyConfiguration")]
    public int SiteSurveyConfigurationId { get; set; }

    public virtual SiteSurveyConfiguration SiteSurveyConfiguration { get; set; }

    public int? MicrotingUid { get; set; }
}