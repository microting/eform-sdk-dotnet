// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.ComponentModel.DataAnnotations;

namespace Microting.eForm.Infrastructure.Data.Entities;

public class FieldValueVersion : BaseEntity
{
    public int? FieldValueId { get; set; }

    public DateTime? DoneAt { get; set; }

    public DateTime? Date { get; set; }

    public int? WorkerId { get; set; }

    public int? CaseId { get; set; }

    public int? FieldId { get; set; }

    public int? CheckListId { get; set; }

    public int? CheckListDuplicateId { get; set; }

    public int? UploadedDataId { get; set; }

    public string Value { get; set; }

    [StringLength(255)] public string Latitude { get; set; }

    [StringLength(255)] public string Longitude { get; set; }

    [StringLength(255)] public string Altitude { get; set; }

    [StringLength(255)] public string Heading { get; set; }

    [StringLength(255)] public string Accuracy { get; set; }
}