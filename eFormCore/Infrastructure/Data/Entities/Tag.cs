// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Microting.eForm.Infrastructure.Data.Entities;

public class Tag : PnBase
{
    public Tag()
    {
        Taggings = new HashSet<Tagging>();
    }

    [StringLength(255)] public string Name { get; set; }

    public int? TaggingsCount { get; set; }

    public virtual ICollection<Tagging> Taggings { get; set; }
}