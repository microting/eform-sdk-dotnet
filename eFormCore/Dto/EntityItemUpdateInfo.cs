// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.eForm.Dto;

public class EntityItemUpdateInfo
{
    public EntityItemUpdateInfo(string entityItemMUid, string status)
    {
        EntityItemMUid = entityItemMUid;
        Status = status;
    }

    public string EntityItemMUid { get; set; }
    public string Status { get; set; }
}