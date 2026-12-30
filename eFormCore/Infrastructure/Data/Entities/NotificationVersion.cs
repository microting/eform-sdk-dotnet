// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Microting.eForm.Infrastructure.Data.Entities;

public class NotificationVersion
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [StringLength(255)] public string WorkflowState { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? MicrotingUid { get; set; }

    public string Transmission { get; set; }

    [StringLength(255)] public string NotificationUid { get; set; }

    public string Activity { get; set; }

    public string Exception { get; set; }

    public string Stacktrace { get; set; }

    public int Version { get; set; }

    [ForeignKey("Notification")] public int NotificationId { get; set; }
}