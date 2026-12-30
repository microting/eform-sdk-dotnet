// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Microting.eForm.Infrastructure.Data.Entities;

public class FieldValue : PnBase
{
    public DateTime? DoneAt { get; set; }

    public DateTime? Date { get; set; }

    [ForeignKey("Worker")] public int? WorkerId { get; set; }

    public int? CaseId { get; set; }

    [ForeignKey("Field")] public int? FieldId { get; set; }

    [ForeignKey("CheckList")] public int? CheckListId { get; set; }

    public int? CheckListDuplicateId { get; set; }

    [ForeignKey("UploadedData")] public int? UploadedDataId { get; set; }

    public string Value { get; set; }

    [StringLength(255)] public string Latitude { get; set; }

    [StringLength(255)] public string Longitude { get; set; }

    [StringLength(255)] public string Altitude { get; set; }

    [StringLength(255)] public string Heading { get; set; }

    [StringLength(255)] public string Accuracy { get; set; }

    public virtual Worker Worker { get; set; }

    public virtual Field Field { get; set; }

    public virtual CheckList CheckList { get; set; }

    public virtual UploadedData UploadedData { get; set; }
}