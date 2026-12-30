// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Microting.eForm.Infrastructure.Data.Entities;

public class Team : PnBase
{
    public Team()
    {
        TeamMembers = new HashSet<TeamMember>();
    }

    [StringLength(255)] public string Name { get; set; }

    public string Description { get; set; }

    public virtual ICollection<TeamMember> TeamMembers { get; set; }
}
