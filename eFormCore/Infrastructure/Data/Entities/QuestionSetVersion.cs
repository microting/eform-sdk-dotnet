// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.ComponentModel.DataAnnotations.Schema;

namespace Microting.eForm.Infrastructure.Data.Entities;

public class QuestionSetVersion : BaseEntity
{
    public string Name { get; set; }

    public bool HasChild { get; set; }

    public bool PossiblyDeployed { get; set; }

    public int ParentId { get; set; }

    public bool Share { get; set; }

    [ForeignKey("QuestionSet")] public int QuestionSetId { get; set; }

    public virtual QuestionSet QuestionSet { get; set; }

    public int? MicrotingUid { get; set; }
}