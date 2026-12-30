// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.ComponentModel.DataAnnotations;

namespace Microting.eForm.Infrastructure.Data.Entities;

public class UploadedDataVersion : BaseEntity
{
    public int? UploadedDataId { get; set; }

    public int? UploaderId { get; set; }

    [StringLength(255)] public string Checksum { get; set; }

    [StringLength(255)] public string Extension { get; set; }

    [StringLength(255)] public string CurrentFile { get; set; }

    [StringLength(255)] public string UploaderType { get; set; }

    [StringLength(255)] public string FileLocation { get; set; }

    [StringLength(255)] public string FileName { get; set; }

    public DateTime? ExpirationDate { get; set; }

    public short? Local { get; set; }

    public int? TranscriptionId { get; set; }

    public string OriginalFileLocation { get; set; }
}