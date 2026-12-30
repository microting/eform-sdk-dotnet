// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.ComponentModel.DataAnnotations;

namespace Microting.eForm.Infrastructure.Data.Entities;

public class EntityGroupVersion : BaseEntity
{
    public int EntityGroupId { get; set; }

    public string MicrotingUid { get; set; }

    public string Name { get; set; }

    [StringLength(50)] public string Type { get; set; }

    public string Description { get; set; }

    public bool Locked { get; set; }

    public bool Editable { get; set; }
}